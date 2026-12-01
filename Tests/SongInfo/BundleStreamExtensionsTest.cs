using Bnfour.MuseDashMods.SongInfo.Data;
using Bnfour.MuseDashMods.SongInfo.Exceptions;
using Bnfour.MuseDashMods.SongInfo.Extensions;

namespace Bnfour.MuseDashMods.Tests.SongInfo;

public class BundleStreamExtensionsTest
{
    private readonly MemoryStream stream = new();

    [Fact]
    public void AligningWorks()
    {
        const int max = 33;
        stream.Write(Enumerable.Range(0, max).Select(i => (byte)i).ToArray());
        for (int i = 0; i < max; i++)
        {
            stream.Seek(i, SeekOrigin.Begin);
            stream.AlignForward(0x10);

            Assert.Equal(0, stream.Position % 0x10);
            Assert.True(stream.Position >= i);
        }
    }

    [Theory]
    [InlineData(-2)]
    [InlineData(0)]
    [InlineData(1)]
    public void AligningHasValidation(int position)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => stream.AlignForward(position));
    }

    [Fact]
    public void ReadStringWorks()
    {
        string[] strings = ["fOrSeN", "FoRsEn", "i'm your number one fan", string.Empty];
        // the last \0 is intentionally omitted, the code takes any value < 1 (0 for actual string termination, -1 for stream end) as a string end
        stream.Write([
            102, 79, 114, 83, 101, 78, 0,
            70, 111, 82, 115, 69, 110, 0,
            105, 39, 109, 32, 121, 111, 117, 114, 32, 110, 117, 109, 98, 101, 114, 32, 111, 110, 101, 32, 102, 97, 110
        ]);
        stream.Seek(0, SeekOrigin.Begin);
        foreach (var s in strings)
        {
            Assert.Equal(s, stream.ReadString());
        }
    }

    [Fact]
    public void ReadStringWorksNt()
    {
        string[] strings = ["<3", "robot", "nice", "tasty", "crunchy"];
        stream.Write([
            0x3c, 0x33, 0x0,
            0x72, 0x6f, 0x62, 0x6f, 0x74, 0x0,
            0x6e, 0x69, 0x63, 0x65, 0x0,
            0x74, 0x61, 0x73, 0x74, 0x79, 0x0,
            0x63, 0x72, 0x75, 0x6e, 0x63, 0x68, 0x79, 0x0
        ]);
        stream.Seek(0, SeekOrigin.Begin);
        foreach (var s in strings)
        {
            Assert.Equal(s, stream.ReadString());
        }
    }

    [Fact]
    public void SkipStringWorks()
    {
        stream.Write([
            102, 79, 114, 83, 101, 78, 0,
            70, 111, 82, 115, 69, 110, 0,
            105, 39, 109, 32, 121, 111, 117, 114, 32, 110, 117, 109, 98, 101, 114, 32, 111, 110, 101, 32, 102, 97, 110
        ]);
        stream.Seek(0, SeekOrigin.Begin);

        stream.SkipString();
        stream.SkipString();

        Assert.Equal("i'm your number one fan", stream.ReadString());
    }

    [Theory]
    [InlineData(new byte[] { 0, 0 }, 0)]
    [InlineData(new byte[] { 0x00, 0x07 }, 7)]
    [InlineData(new byte[] { 0x01, 0x23 }, 0x0123)]
    [InlineData(new byte[] { 0xc0, 0xde }, -16_162)]
    [InlineData(new byte[] { 0xff, 0xff }, -1)]
    [InlineData(new byte[] { 0xff, 0xfe }, -2)]
    [InlineData(new byte[] { 0x7f, 0xff }, short.MaxValue)]
    [InlineData(new byte[] { 0x80, 0x00 }, short.MinValue)]
    public void ReadShortWorks(byte[] raw, short expected)
    {
        stream.Write(raw);
        stream.Seek(0, SeekOrigin.Begin);

        Assert.Equal(expected, stream.ReadShort());
    }

    [Theory]
    [InlineData(new byte[] { 0, 0, 0, 0 }, false, 0)]
    [InlineData(new byte[] { 0, 0, 0, 7 }, false, 7)]
    [InlineData(new byte[] { 0x01, 0x23, 0x45, 0x67 }, false, 0x01_23_45_67)]
    [InlineData(new byte[] { 0xc0, 0xde, 0xff, 0xff }, false, -1_059_127_297)]
    [InlineData(new byte[] { 0xff, 0xff, 0xff, 0xff }, false, -1)]
    [InlineData(new byte[] { 0xff, 0xff, 0xff, 0x01 }, false, -255)]
    [InlineData(new byte[] { 0x7f, 0xff, 0xff, 0xfe }, false, int.MaxValue - 1)]
    [InlineData(new byte[] { 0x80, 0x00, 0x00, 0x00 }, false, int.MinValue)]
    // endian switch
    [InlineData(new byte[] { 0, 0, 0, 0 }, true, 0)]
    [InlineData(new byte[] { 0, 0, 0, 7 }, true, 7 * 16_777_216)]
    [InlineData(new byte[] { 0x01, 0x23, 0x45, 0x67 }, true, 0x67_45_23_01)]
    [InlineData(new byte[] { 0xc0, 0xde, 0xff, 0xff }, true, -8512)]
    [InlineData(new byte[] { 0xff, 0xff, 0xff, 0xff }, true, -1)]
    [InlineData(new byte[] { 0xff, 0xff, 0xff, 0x01 }, true, 0x01_ff_ff_ff)]
    [InlineData(new byte[] { 0x7f, 0xff, 0xff, 0xfe }, true, -16_777_345)]
    [InlineData(new byte[] { 0x80, 0x00, 0x00, 0x00 }, true, 128)]
    public void ReadIntWorks(byte[] raw, bool isLittleEndian, int expected)
    {
        stream.Write(raw);
        stream.Seek(0, SeekOrigin.Begin);

        Assert.Equal(expected, stream.ReadInt(isLittleEndian));
    }

    [Theory]
    [InlineData(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 }, 0)]
    [InlineData(new byte[] { 0, 0, 0, 0, 0, 0, 0, 7 }, 7)]
    [InlineData(new byte[] { 0x01, 0x23, 0x45, 0x67, 0x89, 0xab, 0xcd, 0xef }, 0x0123456789abcdef)]
    [InlineData(new byte[] { 0xc0, 0xde, 0xff, 0xff, 0x67, 0x67, 0x67, 0x67 }, -4_548_917_101_181_048_985)]
    [InlineData(new byte[] { 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff }, -1)]
    [InlineData(new byte[] { 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xf0, 0x0f }, -4_081)]
    [InlineData(new byte[] { 0x7f, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff }, long.MaxValue)]
    [InlineData(new byte[] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01 }, long.MinValue + 1)]
    public void ReadLongWorks(byte[] raw, long expected)
    {
        stream.Write(raw);
        stream.Seek(0, SeekOrigin.Begin);

        Assert.Equal(expected, stream.ReadLong());
    }


    [Fact]
    public void ReadNumbersThrowOnInsufficientData()
    {
        stream.Write([0xdd]);

        stream.Seek(0, SeekOrigin.Begin);
        Assert.Throws<InvalidOperationException>(() => { var xdd = stream.ReadShort(); });

        stream.Seek(0, SeekOrigin.Begin);
        Assert.Throws<InvalidOperationException>(() => { var xdd = stream.ReadInt(); });

        stream.Seek(0, SeekOrigin.Begin);
        Assert.Throws<InvalidOperationException>(() => { var xdd = stream.ReadLong(); });
    }

    [Fact]
    public void ReadBlockWorks()
    {
        // completely fabricated, in real usage it's also read from the file
        var uncompressedMeta = new BundleBlockMeta(0x100, 0, 256, 256, BundleBlockMeta.NoCompression);
        var compressedMeta = new BundleBlockMeta(0x200, 0x100, 17, 256, BundleBlockMeta.LZ4HC);

        var uncompressedOriginal = new byte[256];
        for (int i = 0; i < 256; i++)
        {
            uncompressedOriginal[i] = (byte)i;
        }

        using (StreamReader fileStreamReader = new("./Data/read-block-test-data.bin"))
        {
            var fileStream = fileStreamReader.BaseStream;

            var array = fileStream.ReadBlock(uncompressedMeta);
            Assert.Equal(uncompressedOriginal, array);
            //   [sic]
            var forens = fileStream.ReadBlock(compressedMeta);
            // a silly way to utilize the MemoryStream provided to all tests here
            stream.Write(forens);
            stream.Seek(0, SeekOrigin.Begin);
            // 256 bytes of buffer = 36 × "forsen\0" + "fors"
            for (int f = 0; f < 36; f++)
            {
                Assert.Equal("forsen", stream.ReadString());
            }
            Assert.Equal("fors", stream.ReadString());
        }
    }

    [Fact]
    public void ReadBlockThrowsOnBadCompression()
    {
        // 123 is not 3 nor 0, the more you know
        var badMeta = new BundleBlockMeta(0x100, 0, 256, 256, 123);
        using (StreamReader fileStreamReader = new("./Data/read-block-test-data.bin"))
        {
            var fileStream = fileStreamReader.BaseStream;

            Assert.Throws<BlockParseException>(() => fileStream.ReadBlock(badMeta));
        }
    }

    [Fact]
    public void ReadBlockThrowsOnMetaMismatch()
    {
        // a non-compressed block obviously must have sizes matching
        var badMeta1 = new BundleBlockMeta(0x100, 0, 256, 512, BundleBlockMeta.NoCompression);
        // it's harder to predict with compression, we're just 1 byte off here
        var badMeta2 = new BundleBlockMeta(0x200, 0x100, 17, 257, BundleBlockMeta.LZ4HC);

        using (StreamReader fileStreamReader = new("./Data/read-block-test-data.bin"))
        {
            var fileStream = fileStreamReader.BaseStream;

            Assert.Throws<BlockParseException>(() => fileStream.ReadBlock(badMeta1));
            Assert.Throws<BlockParseException>(() => fileStream.ReadBlock(badMeta2));
        }

        // also test the case where there's no data to read at the first place,
        // just try to read from the empty stream
        var actuallyOkayMetaButItWontSaveIt = new BundleBlockMeta(0x200, 0x100, 17, 256, BundleBlockMeta.LZ4HC);
        Assert.Throws<BlockParseException>(() => stream.ReadBlock(actuallyOkayMetaButItWontSaveIt));

        // decompressed offset mismatches are currently not tested
    }

}
