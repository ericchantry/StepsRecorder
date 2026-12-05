using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class ColorMathTests
{
    [Fact]
    public void FromHex_ReadsRgbAndIgnoresAlpha()
    {
        Assert.Equal(new Rgb(0x00, 0x5F, 0xB8), Rgb.FromHex("#005FB8"));
        Assert.Equal(new Rgb(0x00, 0x5F, 0xB8), Rgb.FromHex("#FF005FB8"));
        Assert.Equal("#005FB8", Rgb.FromHex("#005FB8").ToString());
    }

    [Fact]
    public void Mix_MovesPartWayAndClamps()
    {
        var black = new Rgb(0, 0, 0);
        var white = new Rgb(255, 255, 255);

        Assert.Equal(new Rgb(128, 128, 128), ColorMath.Mix(black, white, 0.5));
        Assert.Equal(black, ColorMath.Mix(black, white, -1));
        Assert.Equal(white, ColorMath.Mix(black, white, 2));
    }

    [Fact]
    public void Contrast_MatchesWcagExtremes()
    {
        Assert.Equal(21, ColorMath.Contrast(new Rgb(0, 0, 0), new Rgb(255, 255, 255)), 1);
        Assert.Equal(1, ColorMath.Contrast(new Rgb(90, 90, 90), new Rgb(90, 90, 90)), 3);
    }

    [Theory]
    [InlineData("#005FB8", "#FFFFFF")] // Windows blue, light theme accent
    [InlineData("#60CDFF", "#000000")] // Windows blue, dark theme accent
    [InlineData("#FFB900", "#000000")] // yellow accent
    [InlineData("#C239B3", "#FFFFFF")] // purple accent
    public void TextOn_PicksReadableText(string fill, string expected)
    {
        Assert.Equal(expected, ColorMath.TextOn(Rgb.FromHex(fill)).ToString());
    }

    [Theory]
    [InlineData("#005FB8")]
    [InlineData("#60CDFF")]
    [InlineData("#FFB900")]
    [InlineData("#C239B3")]
    [InlineData("#107C10")]
    [InlineData("#E81123")]
    public void TextOn_AlwaysReachesLargeTextContrast(string fill)
    {
        var accent = Rgb.FromHex(fill);

        Assert.True(ColorMath.Contrast(ColorMath.TextOn(accent), accent) >= 3.0);
    }
}
