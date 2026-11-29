using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using K4os.Compression.LZ4;

using Bnfour.MuseDashMods.SongInfo.Extensions;
using Bnfour.MuseDashMods.SongInfo.Exceptions;
using Bnfour.MuseDashMods.SongInfo.Data;

namespace Bnfour.MuseDashMods.SongInfo.Utilities;

internal class MusicBundleParser(string bundlePath)
{
    // the actual duration float starts 20 bytes earlier
    private static readonly byte[] Pattern = Encoding.ASCII.GetBytes("archive:/");

    // used to report parsing errors via exceptions
    private readonly string _bundleFilename = Path.GetFileName(bundlePath);

    internal float GetDuration()
    {
        // assume the file exists, check is done before calling
        using (var bundleFileStreamReader = new StreamReader(bundlePath))
        {
            // stores the blocks already read for this file
            Dictionary<BundleBlockMeta, byte[]> blockCache = new();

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

            bundleFileStream.AlignForward(0x10);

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
                var directoryInfoContainingBlocks = ContainingBlocks(blocksMeta, directoryInfoOffset, directoryInfoSize);
                ThrowIfNot(directoryInfoContainingBlocks.Any());

                // offset to data start + offset to AudioClip's data from here
                long finalDataOffset = 0;

                using (MemoryStream directoryInfoStream = new(directoryInfoContainingBlocks.Sum(b => b.DecompressedSize)))
                {
                    foreach (var block in directoryInfoContainingBlocks)
                    {
                        directoryInfoStream.Write(LoadBlock(bundleFileStream, block, blockCache));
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

                    // ====================================
                    // SWITCH TO LITTLE-ENDIAN HAPPENS HERE
                    // ====================================

                    var typeCount = directoryInfoStream.ReadInt(true);
                    int audioClipIndex = -1;
                    for (int k = 0; k < typeCount; k++)
                    {
                        var clsId = directoryInfoStream.ReadInt(true);
                        // TODO 83 = AudioClip, some kind of constants class?
                        if (clsId == 83)
                        {
                            audioClipIndex = k;
                        }
                        // skip some info, MonoBehavior (clsId 114) has 16 more bytes of something
                        directoryInfoStream.Seek(3 + 16 + (clsId == 114 ? 16 : 0), SeekOrigin.Current);
                        var nodeCount = directoryInfoStream.ReadInt(true);
                        var stringBufferSize = directoryInfoStream.ReadInt(true);

                        // skip nodes (32 bytes each), the entire buffer, and another 4 bytes
                        directoryInfoStream.Seek(nodeCount * 32 + stringBufferSize + 4, SeekOrigin.Current);
                    }

                    ThrowIfNot(audioClipIndex >= 0);

                    var objectCount = directoryInfoStream.ReadInt(true);
                    directoryInfoStream.AlignForward(4);
                    for (int k = 0; k < objectCount; k++)
                    {
                        // we only care about index (to match against AudioClip's one)
                        // and offset, all other data is ignored
                        directoryInfoStream.Seek(8, SeekOrigin.Current);
                        var objectOffset = directoryInfoStream.ReadInt(true);
                        directoryInfoStream.Seek(4, SeekOrigin.Current);
                        var objectIndex = directoryInfoStream.ReadInt(true);
                        if (objectIndex == audioClipIndex)
                        {
                            finalDataOffset += objectOffset;
                            break;
                        }
                    }

                    // finally, we have the offset at which the AudioClip's meta is actually stored
                    var dataContainingBlocks = ContainingBlocks(blocksMeta, finalDataOffset, directoryInfoSize);
                    ThrowIfNot(dataContainingBlocks.Any());

                    using (MemoryStream finalDataStream = new(dataContainingBlocks.Sum(b => b.DecompressedSize)))
                    {
                        foreach (var block in dataContainingBlocks)
                        {
                            finalDataStream.Write(LoadBlock(bundleFileStream, block, blockCache));
                        }
                        // with the data available, find the "archive:/" as before, and count 20 bytes back
                        // (going forward is harder because amount of fields seem to vary for some of the bundles)

                        if (finalDataStream.TryGetBuffer(out var buffer))
                        {
                            var span = buffer.AsSpan();
                            var index = span.IndexOf(Pattern);
                            // we're really sure we have this at offsets greater that 20,
                            // as we loaded all the blocks that hold this data
                            if (index >= 20)
                            {
                                return BinaryPrimitives.ReadSingleLittleEndian(span[(index - 20)..(index - 16)]);
                            }
                        }
                    }
                }
            }
            throw new VeryUnluckyException("Should literally never happen. WTF is going on?", _bundleFilename);
        }
    }

    private void ThrowIfNot(bool condition)
    {
        if (!condition)
        {
            throw new BundleParseException(_bundleFilename);
        }
    }

    // TODO move to somewhere else?

    private byte[] LoadBlock(Stream s, BundleBlockMeta meta, Dictionary<BundleBlockMeta, byte[]> cache)
    {
        if (cache.TryGetValue(meta, out var cached))
        {
            return cached;
        }
        cache[meta] = s.ReadBlock(meta);
        return cache[meta];
    }

    private IEnumerable<BundleBlockMeta> ContainingBlocks(IEnumerable<BundleBlockMeta> blocks, long offset, long size)
        => blocks.Where(b =>
            (b.DecompressedOffset <= offset && offset <= (b.DecompressedOffset + b.DecompressedSize))
            || (b.DecompressedOffset <= (offset + size) && (offset + size) <= (b.DecompressedOffset + b.DecompressedSize)));
}
