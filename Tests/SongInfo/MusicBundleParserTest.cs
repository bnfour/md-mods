using Bnfour.MuseDashMods.SongInfo.Utilities;

namespace Bnfour.MuseDashMods.Tests.SongInfo;

public class MusicBundleParserTest
{
    [Theory]
    [InlineData("./Data/MusicBundles/h.bundle")]
    // now works even with tampered bundles simulating very improbable edge cases!
    [InlineData("./Data/MusicBundles/h-torn-1.bundle")]
    [InlineData("./Data/MusicBundles/h-torn-2.bundle")]
    public void ParsingWorksInGeneral(string bundlePath)
    {
        var rawDuration = new MusicBundleParser(bundlePath).GetDuration();

        // raw duration data is 0x00872a40, little-endian single
        Assert.Equal(2.6644f, rawDuration, 0.0001f);
    }
}
