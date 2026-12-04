namespace OpenSteps.Core.Services;

/// <summary>The text sizes offered in settings, and the limits for scaling the recorder bar by its corner.</summary>
public static class UiScale
{
    public const double MinimumBarScale = 0.75;
    public const double MaximumBarScale = 2.0;

    /// <summary>The text sizes offered in settings, smallest first.</summary>
    public static IReadOnlyList<(string Label, double Scale)> TextSizes { get; } =
    [
        ("Small", 0.9),
        ("Normal", 1.0),
        ("Large", 1.15),
        ("Larger", 1.3),
        ("Largest", 1.5)
    ];

    /// <summary>The offered text size nearest to <paramref name="scale"/> (a hand-edited settings file may hold anything).</summary>
    public static double NormalizeTextScale(double scale)
    {
        if (double.IsNaN(scale) || double.IsInfinity(scale))
        {
            return 1.0;
        }

        return TextSizes.MinBy(size => Math.Abs(size.Scale - scale)).Scale;
    }

    public static double ClampBarScale(double scale)
    {
        if (double.IsNaN(scale) || double.IsInfinity(scale))
        {
            return 1.0;
        }

        return Math.Clamp(scale, MinimumBarScale, MaximumBarScale);
    }
}
