using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

using K4os.Compression.LZ4;

using Bnfour.MuseDashMods.SongInfo.Extensions;
using Bnfour.MuseDashMods.SongInfo.Exceptions;
using Bnfour.MuseDashMods.SongInfo.Data;
using System.Linq;

namespace Bnfour.MuseDashMods.SongInfo.Utilities;

internal class MusicBundleParser(string bundlePath)
{
    // the actual duration float starts 20 bytes earlier
    // might break if more than one AudioClip (or non-code asset in general) is ever packed into a bundle
    private static readonly byte[] Pattern = Encoding.ASCII.GetBytes("archive:/");

    // used to report parsing errors via exceptions
    private readonly string _bundleFilename = Path.GetFileName(bundlePath);

    internal float GetDuration()
    {
        // assume the file exists, check is done before calling
        using (var bundleFileStreamReader = new StreamReader(bundlePath))
        {
            var bundleFileStream = bundleFileStreamReader.BaseStream;
            // parse the header
            var fileMagic = bundleFileStream.ReadString();
            ThrowIfNot(fileMagic == "UnityFS");

            var bundleVersion = bundleFileStream.ReadInt();
            ThrowIfNot(bundleVersion == 7);

            var webPlayerVersion = bundleFileStream.ReadString();
            ThrowIfNot(webPlayerVersion == "5.x.x");

            var unityVersion = bundleFileStream.ReadString();
            ThrowIfNot(unityVersion[0..7] == "2019.4.");

            var fileSize = bundleFileStream.ReadLong();
            ThrowIfNot(fileSize == new FileInfo(bundlePath).Length);

            var compressedDataSize = bundleFileStream.ReadInt();
            var decompressedDataSize = bundleFileStream.ReadInt();
            ThrowIfNot(compressedDataSize <= decompressedDataSize);

            var flags = bundleFileStream.ReadInt();
            // 0x43 = block and directory info combined, LZ4HC compression
            ThrowIfNot(flags == 0x43);

            bundleFileStream.AlignTo0x10Forward();

            var compressedMetadataBuffer = new byte[compressedDataSize];
            var bytesRead = bundleFileStream.Read(compressedMetadataBuffer, 0, compressedMetadataBuffer.Length);
            ThrowIfNot(bytesRead == compressedMetadataBuffer.Length);
            var decompressedMetadataBuffer = new byte[decompressedDataSize];

            var decompressedBytesWritten = LZ4Codec.Decode(compressedMetadataBuffer, 0, compressedDataSize, decompressedMetadataBuffer, 0, decompressedDataSize);
            ThrowIfNot(decompressedBytesWritten == decompressedDataSize);
            // read blocks metadata
            var blocksMeta = new List<BundleBlockMeta>();
            long compressedOffsetAccumulator = bundleFileStream.Position;
            long decompressedOffsetAccumulator = 0;
            // TODO consider a struct for directory meta too
            long directoryInfoOffset = -1;
            long directoryInfoSize = -1;

            using (var metadataStream = new MemoryStream(decompressedMetadataBuffer))
            {
                // skip hash (zeroed anyway?)
                metadataStream.Seek(16, SeekOrigin.Begin);
                var blockCount = metadataStream.ReadInt();
                for (int i = 0; i < blockCount; i++)
                {
                    var blockDecompressedSize = metadataStream.ReadInt();
                    var blockCompressedSize = metadataStream.ReadInt();
                    var blockFlags = metadataStream.ReadShort();

                    // LZ4HC or nothing, others are not supported
                    ThrowIfNot(blockFlags == 3 || blockFlags == 0);

                    blocksMeta.Add(new(compressedOffsetAccumulator, decompressedOffsetAccumulator, blockCompressedSize, blockDecompressedSize, blockFlags));

                    compressedOffsetAccumulator += blockCompressedSize;
                    decompressedOffsetAccumulator += blockDecompressedSize;
                }
                // find the DirectoryInfo containing the SerializedFile
                var directoryInfoCount = metadataStream.ReadInt();
                for (int j = 0; j < directoryInfoCount; j++)
                {
                    // TODO the naming is meh as it clashes with the vars to keep search results defined before
                    var currentDirectoryInfoOffset = metadataStream.ReadLong();
                    var currentDirectoryInfoSize = metadataStream.ReadLong();
                    var currentDirectoryInfoFlags = metadataStream.ReadInt();
                    // TODO bring SkipString from prototype project?
                    var _ = metadataStream.ReadString();

                    if (currentDirectoryInfoFlags == 4)
                    {
                        ThrowIfNot(currentDirectoryInfoOffset >= 0 && currentDirectoryInfoSize > 0);
                        directoryInfoOffset = currentDirectoryInfoOffset;
                        directoryInfoSize = currentDirectoryInfoSize;

                        break;
                    }
                }

                ThrowIfNot(directoryInfoOffset >= 0 && directoryInfoSize > 0);

                // find the blocks that contain the DirectoryInfo bytes
                // (one in most cases)
                var directoryInfoContainingBlocks = blocksMeta.Where(b =>
                    (b.DecompressedOffset <= directoryInfoOffset && directoryInfoOffset <= (b.DecompressedOffset + b.DecompressedSize))
                    || (b.DecompressedOffset <= (directoryInfoOffset + directoryInfoSize) && (directoryInfoOffset + directoryInfoSize) <= (b.DecompressedOffset + b.DecompressedSize)));
                ThrowIfNot(directoryInfoContainingBlocks.Any());

                // offset to data start + offset to AudioClip's data from here
                long finalDataOffset = 0;

                using (MemoryStream directoryInfoStream = new(directoryInfoContainingBlocks.Sum(b => b.DecompressedSize)))
                {
                    foreach (var block in directoryInfoContainingBlocks)
                    {
                        directoryInfoStream.Write(bundleFileStream.ReadBlock(block));
                    }
                    directoryInfoStream.Seek(directoryInfoOffset - directoryInfoContainingBlocks.First().DecompressedOffset, SeekOrigin.Begin);

                    var metaSize = directoryInfoStream.ReadInt();
                    var directoryInfoActualSize = directoryInfoStream.ReadInt();
                    ThrowIfNot(directoryInfoActualSize == directoryInfoSize);
                    var version = directoryInfoStream.ReadInt();
                    // matches Unity 2019.4
                    ThrowIfNot(version == 21);
                    // where the actual data for all assets start
                    var dataOffset = directoryInfoStream.ReadInt();
                    finalDataOffset += dataOffset;
                    var endianFlag = directoryInfoStream.ReadByte();
                    // the meta is always big endian, but the data itself is supposed to be little-endian
                    ThrowIfNot(endianFlag == 0);
                    // 3 bytes padding
                    directoryInfoStream.Seek(3, SeekOrigin.Current);
                    // TODO can't remember what exactly is skipped here
                    var _ = directoryInfoStream.ReadString();
                    directoryInfoStream.Seek(4, SeekOrigin.Current);
                    // TODO what's this exactly?
                    var tree = directoryInfoStream.ReadByte();
                    ThrowIfNot(tree == 1);

                    // SWITCH TO LITTLE-ENDIAN HAPPENS HERE

                    // TODO load type data, find AudioClip -> offset
                }
            }
            foreach (var meta in blocksMeta)
            {
                var decompressedBuffer = bundleFileStream.ReadBlock(meta);
                var idx = decompressedBuffer.AsSpan().IndexOf(Pattern);
                if (idx != -1)
                {
                    // we might get giga unlucky -- the meta we're searching for
                    // has a very slim chance to be spread between two blocks
                    // (so far, none of the game's bundles had this)
                    // while i do test for such cases, i have no plans to implement anything to mitigate this
                    // until a vanilla game bundle is formed that way
                    if (idx < 20)
                    {
                        throw new VeryUnluckyException("The duration float is in the previous block.", _bundleFilename);
                    }
                    return BinaryPrimitives.ReadSingleLittleEndian(decompressedBuffer.AsSpan()[(idx - 20)..(idx - 16)]);
                }
            }
            throw new VeryUnluckyException("Unable to locate the anchor string -- split between blocks?", _bundleFilename);
        }
    }

    private void ThrowIfNot(bool condition)
    {
        if (!condition)
        {
            throw new BundleParseException(_bundleFilename);
        }
    }
}
