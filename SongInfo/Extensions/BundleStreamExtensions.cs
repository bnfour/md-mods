using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

using K4os.Compression.LZ4;

using Bnfour.MuseDashMods.SongInfo.Data;
using Bnfour.MuseDashMods.SongInfo.Exceptions;

namespace Bnfour.MuseDashMods.SongInfo.Extensions;

/// <summary>
/// Extension methods used to read binary asset bundle file.
/// </summary>
internal static class BundleStreamExtensions
{
    // too bad this runtime does not allow to use generic ReadOnlySpan
    private static T Read<T>(Stream s, Func<byte[], T> converter)
    {
        var buffer = new byte[Marshal.SizeOf<T>()];

        // too bad ReadExactly was introduced in .NET 7
        var bytesRead = s.Read(buffer, 0, buffer.Length);
        if (bytesRead != buffer.Length)
        {
            throw new InvalidOperationException("Not enough data in the stream to produce meaningful result.");
        }

        return converter(buffer);
    }

    internal static void AlignForward(this Stream s, int position)
    {
        if (position <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(position), "Invalid position. Too small to meaningfully align.");
        }

        var currentPosition = s.Position;
        if (currentPosition % position != 0)
        {
            s.Seek(position - currentPosition % position, SeekOrigin.Current);
        }
    }

    internal static string ReadString(this Stream s)
    {
        var bytes = new List<byte>();
        int b;
        while ((b = s.ReadByte()) > 0)
        {
            bytes.Add((byte)b);
        }
        return Encoding.ASCII.GetString([.. bytes]);
    }

    internal static void SkipString(this Stream s)
    {
        while ((_ = s.ReadByte()) != 0) { }
    }

    internal static short ReadShort(this Stream s)
        => Read(s, array => BinaryPrimitives.ReadInt16BigEndian(array.AsSpan()));

    // all data in headers is big-endian, then it switches to little-endian mid DirectoryInfo
    // thankfully, we only have to read ints from this point onward
    internal static int ReadInt(this Stream s, bool littleEndian = false)
        => Read(s, array => littleEndian
            ? BinaryPrimitives.ReadInt32LittleEndian(array.AsSpan())
            : BinaryPrimitives.ReadInt32BigEndian(array.AsSpan()));

    internal static long ReadLong(this Stream s)
        => Read(s, array => BinaryPrimitives.ReadInt64BigEndian(array.AsSpan()));

    // be careful to run it only on the outermost stream reading the file directly
    internal static byte[] ReadBlock(this Stream s, BundleBlockMeta meta)
    {
        var decompressedBuffer = new byte[meta.DecompressedSize];

        s.Seek(meta.CompressedOffset, SeekOrigin.Begin);
        if (meta.Flags == BundleBlockMeta.LZ4HC)
        {
            var compressedBuffer = new byte[meta.CompressedSize];
            var bytesRead = s.Read(compressedBuffer, 0, compressedBuffer.Length);
            ThrowIfNot(bytesRead == compressedBuffer.Length);
            var decompressedBytesWritten = LZ4Codec.Decode(compressedBuffer, 0, compressedBuffer.Length, decompressedBuffer, 0, decompressedBuffer.Length);
            ThrowIfNot(decompressedBytesWritten == decompressedBuffer.Length);
        }
        else
        {
            ThrowIfNot(meta.Flags == BundleBlockMeta.NoCompression);
            var bytesRead = s.Read(decompressedBuffer, 0, decompressedBuffer.Length);
            ThrowIfNot(bytesRead == decompressedBuffer.Length);
        }

        return decompressedBuffer;
    }

    private static void ThrowIfNot(bool condition)
    {
        if (!condition)
        {
            throw new BlockParseException();
        }
    }
}
