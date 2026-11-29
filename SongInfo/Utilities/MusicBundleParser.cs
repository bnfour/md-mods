using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using K4os.Compression.LZ4;

using Bnfour.MuseDashMods.SongInfo.Extensions;
using Bnfour.MuseDashMods.SongInfo.Exceptions;
using Bnfour.MuseDashMods.SongInfo.Data;

namespace Bnfour.MuseDashMods.SongInfo.Utilities;

internal class MusicBundleParser(string bundlePath)
{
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
            (long offset, long size)? directoryInfoMeta = null;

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
                    ThrowIfNot(blockFlags == BundleBlockMeta.LZ4HC || blockFlags == BundleBlockMeta.NoCompression);

                    blocksMeta.Add(new(compressedOffsetAccumulator, decompressedOffsetAccumulator, blockCompressedSize, blockDecompressedSize, blockFlags));

                    compressedOffsetAccumulator += blockCompressedSize;
                    decompressedOffsetAccumulator += blockDecompressedSize;
                }
                // find the DirectoryInfo containing the SerializedFile
                var directoryInfoCount = metadataStream.ReadInt();
                for (int j = 0; j < directoryInfoCount; j++)
                {
                    var currentDirectoryInfoOffset = metadataStream.ReadLong();
                    var currentDirectoryInfoSize = metadataStream.ReadLong();
                    var currentDirectoryInfoFlags = metadataStream.ReadInt();
                    metadataStream.SkipString();

                    if (currentDirectoryInfoFlags == 4)
                    {
                        ThrowIfNot(currentDirectoryInfoOffset >= 0 && currentDirectoryInfoSize > 0);
                        directoryInfoMeta = (currentDirectoryInfoOffset, currentDirectoryInfoSize);

                        break;
                    }
                }

                ThrowIfNot(directoryInfoMeta != null && directoryInfoMeta.Value.offset >= 0 && directoryInfoMeta.Value.size > 0);

                // find the blocks that contain the DirectoryInfo bytes
                // (one in most cases)
                var directoryInfoContainingBlocks = ContainingBlocks(blocksMeta, directoryInfoMeta.Value.offset, directoryInfoMeta.Value.size);
                ThrowIfNot(directoryInfoContainingBlocks.Any());

                // offset to data start + offset to AudioClip's data from here
                long finalDataOffset = 0;

                using (MemoryStream directoryInfoStream = new(directoryInfoContainingBlocks.Sum(b => b.DecompressedSize)))
                {
                    foreach (var block in directoryInfoContainingBlocks)
                    {
                        directoryInfoStream.Write(LoadBlock(bundleFileStream, block, blockCache));
                    }
                    directoryInfoStream.Seek(directoryInfoMeta.Value.offset - directoryInfoContainingBlocks.First().DecompressedOffset, SeekOrigin.Begin);

                    var metaSize = directoryInfoStream.ReadInt();
                    var directoryInfoActualSize = directoryInfoStream.ReadInt();
                    ThrowIfNot(directoryInfoActualSize == directoryInfoMeta.Value.size);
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

                    // ====================================
                    // SWITCH TO LITTLE-ENDIAN HAPPENS HERE
                    // ====================================

                    // unity version i'm too lazy to verify
                    directoryInfoStream.SkipString();
                    var platform = directoryInfoStream.ReadInt(true);
                    ThrowIfNot(platform == Constants.StandaloneWin64);
                    // indicates that the fields' schema is included
                    // (single bytes do not have an endian)
                    var enableTreeType = directoryInfoStream.ReadByte();
                    ThrowIfNot(enableTreeType == 1);

                    var typeCount = directoryInfoStream.ReadInt(true);
                    int audioClipIndex = -1;
                    for (int k = 0; k < typeCount; k++)
                    {
                        var clsId = directoryInfoStream.ReadInt(true);
                        if (clsId == Constants.ClsId.AudioClip)
                        {
                            audioClipIndex = k;
                        }
                        // skip some info, MonoBehavior has 16 more bytes of data
                        directoryInfoStream.Seek(3 + 16 + (clsId == Constants.ClsId.MonoBehavior ? 16 : 0), SeekOrigin.Current);
                        var nodeCount = directoryInfoStream.ReadInt(true);
                        var stringBufferSize = directoryInfoStream.ReadInt(true);

                        // skip nodes (32 bytes each), the entire buffer, and another 4 bytes
                        directoryInfoStream.Seek(nodeCount * Constants.NodeSize + stringBufferSize + 4, SeekOrigin.Current);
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
                    // the data we're looking for should be near the offset
                    // 512 bytes should be enough, there's asset name (variable length) and a handful of small fields
                    // (ints, floats, this kind of thing) before the string we're searching for
                    // surely half a kilobyte must be enough, right? right??
                    var dataContainingBlocks = ContainingBlocks(blocksMeta, finalDataOffset, 512);
                    ThrowIfNot(dataContainingBlocks.Any());

                    using (MemoryStream finalDataStream = new(dataContainingBlocks.Sum(b => b.DecompressedSize)))
                    {
                        foreach (var block in dataContainingBlocks)
                        {
                            finalDataStream.Write(LoadBlock(bundleFileStream, block, blockCache));
                        }
                        // with the data available, find the "archive:/" as before, and count 20 bytes back
                        // (going forward from initial offset is harder
                        // because amount of fields seem to vary for some of the bundles)

                        if (finalDataStream.TryGetBuffer(out var buffer))
                        {
                            var span = buffer.AsSpan();
                            var index = span.IndexOf(Constants.Pattern);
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

    // TODO move to somewhere else and maybe even cover with tests?

    private byte[] LoadBlock(Stream s, BundleBlockMeta meta, Dictionary<BundleBlockMeta, byte[]> cache)
    {
        if (cache.TryGetValue(meta, out var cached))
        {
            return cached;
        }
        try
        {
            cache[meta] = s.ReadBlock(meta);
            return cache[meta];
        }
        catch (BlockParseException)
        {
            throw new BundleParseException(_bundleFilename);
        }
    }

    private IEnumerable<BundleBlockMeta> ContainingBlocks(IEnumerable<BundleBlockMeta> blocks, long offset, long size)
        => blocks.Where(b =>
            (b.DecompressedOffset <= offset && offset <= (b.DecompressedOffset + b.DecompressedSize))
            || (b.DecompressedOffset <= (offset + size) && (offset + size) <= (b.DecompressedOffset + b.DecompressedSize)));
}
