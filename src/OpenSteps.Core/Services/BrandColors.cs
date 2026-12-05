namespace OpenSteps.Core.Services;

/// <summary>
/// The OpenSteps accent colour, the blue of the app icon, in the shades the light and dark themes use. It is the
/// same on every PC rather than following the Windows accent colour.
/// </summary>
public static class BrandColors
{
    /// <summary>Buttons, ticks, focus and the chosen item in the light theme. White text on it passes WCAG AA.</summary>
    public static readonly Rgb LightAccent = Rgb.FromHex("#1458E6");

    /// <summary>Accent-coloured text and icons in the light theme.</summary>
    public static readonly Rgb LightInfo = Rgb.FromHex("#0F47C0");

    /// <summary>Buttons, ticks, focus and the chosen item in the dark theme. Black text on it passes WCAG AA.</summary>
    public static readonly Rgb DarkAccent = Rgb.FromHex("#86A8FF");

    /// <summary>Accent-coloured text and icons in the dark theme.</summary>
    public static readonly Rgb DarkInfo = Rgb.FromHex("#A9C1FF");
}
