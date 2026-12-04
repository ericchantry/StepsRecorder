using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class UiScaleTests
{
    [Theory]
    [InlineData(1.0, 1.0)]
    [InlineData(1.3, 1.3)]
    [InlineData(1.2, 1.15)]
    [InlineData(0.1, 0.9)]
    [InlineData(9.0, 1.5)]
    [InlineData(double.NaN, 1.0)]
    public void NormalizeTextScale_PicksTheNearestOfferedSize(double saved, double expected)
    {
        Assert.Equal(expected, UiScale.NormalizeTextScale(saved));
    }

    [Theory]
    [InlineData(1.0, 1.0)]
    [InlineData(1.6, 1.6)]
    [InlineData(0.2, 0.75)]
    [InlineData(5.0, 2.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void ClampBarScale_KeepsTheBarUsable(double requested, double expected)
    {
        Assert.Equal(expected, UiScale.ClampBarScale(requested));
    }

    [Fact]
    public void TextSizes_IncludeNormalAndGrowInOrder()
    {
        Assert.Contains(UiScale.TextSizes, size => size.Scale == 1.0 && size.Label == "Normal");
        Assert.Equal(UiScale.TextSizes.OrderBy(size => size.Scale), UiScale.TextSizes);
    }

    [Fact]
    public void NewSettings_UseNormalSizes()
    {
        var settings = new AppSettings();

        Assert.Equal(1.0, settings.TextScale);
        Assert.Equal(1.0, settings.RecorderBarScale);
    }
}
