using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class ScrollAndWaitStepsTests
{
    private readonly StepTitleGenerator _generator = new();

    [Theory]
    [InlineData(false, -360, -120, "down")]
    [InlineData(false, 240, 120, "up")]
    [InlineData(true, 120, 120, "right")]
    [InlineData(true, -120, -120, "left")]
    [InlineData(false, 0, 120, "up")]
    public void ScrollDirectionIsTheWayThePageMovedOverall(bool horizontal, int total, int last, string expected)
    {
        Assert.Equal(expected, ScrollSteps.Direction(horizontal, total, last));
    }

    [Theory]
    [InlineData(-360, 3)]
    [InlineData(40, 1)]
    [InlineData(0, 1)]
    public void ScrollNotchesAreWholeAndAtLeastOne(int total, int expected)
    {
        Assert.Equal(expected, ScrollSteps.Notches(total));
    }

    [Fact]
    public void ScrollStepsAreNamedAfterTheApp()
    {
        var step = new RecordedStep { ActionType = StepActionType.Scroll, ScrollDirection = "down", ProcessName = "EXCEL", WindowTitle = "Q3 Budget.xlsx - Excel" };
        Assert.Equal("Scroll down in Excel", _generator.Generate(step));

        Assert.Equal("Scroll up", _generator.Generate(new RecordedStep { ActionType = StepActionType.Scroll, ScrollDirection = "up" }));
    }

    [Theory]
    [InlineData(10, "Wait about 10 seconds")]
    [InlineData(12.4, "Wait about 10 seconds")]
    [InlineData(13, "Wait about 15 seconds")]
    [InlineData(3, "Wait about 5 seconds")]
    [InlineData(58, "Wait about 1 minute")]
    [InlineData(89, "Wait about 1 minute")]
    [InlineData(150, "Wait about 3 minutes")]
    public void WaitTitlesRoundTheTime(double seconds, string expected)
    {
        Assert.Equal(expected, WaitSteps.Title(seconds));
        Assert.Equal(expected, _generator.Generate(new RecordedStep { ActionType = StepActionType.Wait, WaitSeconds = seconds }));
    }

    [Theory]
    [InlineData(9.9, 10, false)]
    [InlineData(10, 10, true)]
    [InlineData(45, 30, true)]
    [InlineData(600, 0, false)]
    public void APauseGetsAWaitStepOnlyWhenItIsLongEnough(double pause, int setting, bool expected)
    {
        Assert.Equal(expected, WaitSteps.ShouldAdd(pause, setting));
    }

    [Fact]
    public void WaitStepsAreOnByDefault()
    {
        Assert.Equal(10, new AppSettings().WaitStepSeconds);
        Assert.Contains(new AppSettings().WaitStepSeconds, WaitSteps.Choices);
    }
}
