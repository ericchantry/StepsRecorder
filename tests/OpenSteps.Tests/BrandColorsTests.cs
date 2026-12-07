using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class BrandColorsTests
{
    private static readonly Rgb LightCard = Rgb.FromHex("#FFFFFF");
    private static readonly Rgb LightWindow = Rgb.FromHex("#F3F3F3");
    private static readonly Rgb DarkCard = Rgb.FromHex("#2B2B2B");
    private static readonly Rgb DarkWindow = Rgb.FromHex("#202020");

    [Fact]
    public void LightAccent_TakesWhiteTextAtNormalTextContrast()
    {
        Assert.Equal("#FFFFFF", ColorMath.TextOn(BrandColors.LightAccent).ToString());
        Assert.True(ColorMath.Contrast(BrandColors.LightAccent, LightCard) >= 4.5);
    }

    [Fact]
    public void DarkAccent_TakesBlackTextAtNormalTextContrast()
    {
        Assert.Equal("#000000", ColorMath.TextOn(BrandColors.DarkAccent).ToString());
        Assert.True(ColorMath.Contrast(BrandColors.DarkAccent, new Rgb(0, 0, 0)) >= 4.5);
    }

    [Fact]
    public void AccentText_IsReadableOnTheThemeBackgrounds()
    {
        Assert.True(ColorMath.Contrast(BrandColors.LightInfo, LightCard) >= 4.5);
        Assert.True(ColorMath.Contrast(BrandColors.LightInfo, LightWindow) >= 4.5);
        Assert.True(ColorMath.Contrast(BrandColors.DarkInfo, DarkCard) >= 4.5);
        Assert.True(ColorMath.Contrast(BrandColors.DarkInfo, DarkWindow) >= 4.5);
    }

    [Fact]
    public void Accent_StandsOutFromTheThemeBackgroundsAsAControlColour()
    {
        Assert.True(ColorMath.Contrast(BrandColors.LightAccent, LightWindow) >= 3.0);
        Assert.True(ColorMath.Contrast(BrandColors.DarkAccent, DarkCard) >= 3.0);
        Assert.True(ColorMath.Contrast(BrandColors.DarkAccent, DarkWindow) >= 3.0);
    }
}
