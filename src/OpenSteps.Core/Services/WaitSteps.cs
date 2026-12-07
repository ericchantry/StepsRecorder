namespace OpenSteps.Core.Services;

/// <summary>
/// Wait steps: when nothing happens for a while between two steps (an install running, a page loading), the guide
/// gets a "Wait about 20 seconds" step so the reader knows to wait too.
/// </summary>
public static class WaitSteps
{
    public const int DefaultSeconds = 10;

    /// <summary>The pause lengths offered in settings; 0 is off.</summary>
    public static IReadOnlyList<int> Choices { get; } = [0, 5, 10, 30];

    /// <summary>Whether a pause this long, with this setting, gets a wait step.</summary>
    public static bool ShouldAdd(double pauseSeconds, int settingSeconds)
    {
        return settingSeconds > 0 && pauseSeconds >= settingSeconds;
    }

    /// <summary>"Wait about 15 seconds", "Wait about 1 minute": seconds to the nearest 5, minutes to the nearest minute.</summary>
    public static string Title(double seconds)
    {
        if (seconds < 57.5)
        {
            var rounded = Math.Max(5, (int)Math.Round(seconds / 5, MidpointRounding.AwayFromZero) * 5);
            return $"Wait about {rounded} seconds";
        }

        var minutes = Math.Max(1, (int)Math.Round(seconds / 60, MidpointRounding.AwayFromZero));
        return minutes == 1 ? "Wait about 1 minute" : $"Wait about {minutes} minutes";
    }
}
