namespace OpenSteps.Core.Services;

/// <summary>Scroll steps: wheel notches in one window, close together, make one "Scroll down in Excel" step.</summary>
public static class ScrollSteps
{
    /// <summary>A scroll this long after the last notch, or longer, starts a new step.</summary>
    public static readonly TimeSpan Gap = InputTimelineBuilder.ScrollGap;

    private const int WheelDelta = 120;

    /// <summary>The way the page moved overall. Wheel deltas are positive for up (or right).</summary>
    public static string Direction(bool horizontal, int totalDelta, int lastDelta)
    {
        var delta = totalDelta != 0 ? totalDelta : lastDelta;
        return horizontal
            ? delta > 0 ? "right" : "left"
            : delta > 0 ? "up" : "down";
    }

    /// <summary>Whole notches moved, at least one (touchpads send small deltas).</summary>
    public static int Notches(int totalDelta)
    {
        return Math.Max(1, (int)Math.Round(Math.Abs(totalDelta) / (double)WheelDelta));
    }
}
