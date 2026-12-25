namespace Bnfour.MuseDashMods.SongInfo.Data;

/// <summary>
/// Metadata for blocks of data compressed separately.
/// </summary>
/// <param name="CompressedOffset">Offset at which the compressed block starts in the bundle file.</param>
/// <param name="DecompressedOffset">Offset at which the block's data starts in the uncompressed data, NOT including any bundle data before the blocks.</param>
/// <param name="CompressedSize">Size of the blocks compressed, as present in the bundle.</param>
/// <param name="DecompressedSize">Size of the block's data after decompression.</param>
/// <param name="Flags">Block flags. Used to discern its compression algorithm.</param>
/// <remarks>
/// The offset/size pairs are describing two completely different files.
/// Compressed offset/size are for the blocks within the bundle file: used to seek to and read a block for decompression.
/// Decompressed offset/size describe the data from the blocks only: used to search for actual data — in this case, an AudioClip duration.
/// </remarks>
internal readonly record struct BundleBlockMeta
(
    long CompressedOffset,
    long DecompressedOffset,
    int CompressedSize,
    int DecompressedSize,
    short Flags
)
{
    internal const short NoCompression = 0;
    internal const short LZ4HC = 3;
}
