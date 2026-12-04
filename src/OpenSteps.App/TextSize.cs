using System.Globalization;
using System.Windows;
using OpenSteps.Core.Services;

namespace OpenSteps.App;

/// <summary>
/// The "Text size" setting. Every font size in the app is a "Text.N" resource in App.xaml (N is the normal size);
/// this sets each one to N times the chosen scale, and the windows pick the change up at once.
/// </summary>
public static class TextSize
{
    private const string Prefix = "Text.";

    public static double Current { get; private set; } = 1.0;

    public static void Apply(double scale)
    {
        Current = UiScale.NormalizeTextScale(scale);
        var resources = System.Windows.Application.Current.Resources;
        foreach (var key in resources.Keys.OfType<string>().Where(key => key.StartsWith(Prefix, StringComparison.Ordinal)).ToList())
        {
            if (double.TryParse(key[Prefix.Length..], NumberStyles.Float, CultureInfo.InvariantCulture, out var normal))
            {
                resources[key] = Math.Round(normal * Current, 1);
            }
        }
    }
}
