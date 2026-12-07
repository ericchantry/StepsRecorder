using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class CropToClickTests
{
    /// <summary>A step on a three-monitor desktop (left monitor at x -1920) captured as one 7920 by 1440 image.</summary>
    private static RecordedStep Step(int clickX, int clickY, ScreenBounds? window = null, uint dpi = 96) => new()
    {
        LocalClickX = clickX,
        LocalClickY = clickY,
        ScreenshotWidth = 7920,
        ScreenshotHeight = 1440,
        CapturedBoundsLeft = -1920,
        CapturedBoundsTop = 0,
        WindowBounds = window,
        MonitorDpiX = dpi
    };

    [Fact]
    public void ASmallWindowIsCroppedToTheWholeWindow()
    {
        // A 600 by 400 dialog at screen (100, 200) is at image (2020, 200).
        var crop = ScreenshotEditing.CropAroundClick(Step(2300, 350, new ScreenBounds(100, 200, 600, 400)), 7920, 1440);

        Assert.Equal(new ScreenBounds(2020, 200, 600, 400), crop);
    }

    [Fact]
    public void ABigWindowIsCroppedAroundTheClick()
    {
        // A maximised 3440 by 1400 window; the click is near its right edge, so the area stops at the edge.
        var crop = ScreenshotEditing.CropAroundClick(Step(5300, 700, new ScreenBounds(0, 0, 3440, 1400)), 7920, 1440);

        Assert.Equal(new ScreenBounds(5360 - 1280, 300, 1280, 800), crop);
    }

    [Fact]
    public void TheAreaGrowsWithDisplayScaling()
    {
        var crop = ScreenshotEditing.CropAroundClick(Step(3000, 700, new ScreenBounds(0, 0, 3440, 1400), dpi: 120), 7920, 1440);

        Assert.Equal(new ScreenBounds(3000 - 800, 200, 1600, 1000), crop);
    }

    [Fact]
    public void WithoutTheWindowTheAreaIsAroundTheClickInTheImage()
    {
        var crop = ScreenshotEditing.CropAroundClick(Step(100, 100), 7920, 1440);

        Assert.Equal(new ScreenBounds(0, 0, 1280, 800), crop);
    }

    [Fact]
    public void NothingWhenTheClickIsUnknownOrTheImageIsAnotherOne()
    {
        Assert.Null(ScreenshotEditing.CropAroundClick(new RecordedStep(), 7920, 1440));
        Assert.Null(ScreenshotEditing.CropAroundClick(Step(100, 100), 1920, 1080));
    }

    [Fact]
    public void NothingWhenTheScreenshotIsAlreadyJustTheArea()
    {
        var step = new RecordedStep { LocalClickX = 300, LocalClickY = 200, ScreenshotWidth = 800, ScreenshotHeight = 600 };

        Assert.Null(ScreenshotEditing.CropAroundClick(step, 800, 600));
    }
}
