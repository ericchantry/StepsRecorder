namespace OpenSteps.Core.Services;

/// <summary>An opaque colour, as 0–255 red, green and blue.</summary>
public readonly record struct Rgb(byte R, byte G, byte B)
{
    public static Rgb FromHex(string hex)
    {
        var value = hex.TrimStart('#');
        if (value.Length == 8)
        {
            value = value[2..];
        }

        return new Rgb(
            Convert.ToByte(value[..2], 16),
            Convert.ToByte(value[2..4], 16),
            Convert.ToByte(value[4..6], 16));
    }

    public override string ToString() => $"#{R:X2}{G:X2}{B:X2}";
}

/// <summary>
/// Colour arithmetic for the theme: blending the Windows accent colour into backgrounds, and choosing text that
/// stays readable on whatever accent colour the user has picked (WCAG contrast ratio).
/// </summary>
public static class ColorMath
{
    private static readonly Rgb White = new(255, 255, 255);
    private static readonly Rgb Black = new(0, 0, 0);

    /// <summary><paramref name="from"/> moved <paramref name="amount"/> (0–1) of the way towards <paramref name="to"/>.</summary>
    public static Rgb Mix(Rgb from, Rgb to, double amount)
    {
        amount = Math.Clamp(amount, 0, 1);
        byte Channel(byte a, byte b) => (byte)Math.Round(a + (b - a) * amount);
        return new Rgb(Channel(from.R, to.R), Channel(from.G, to.G), Channel(from.B, to.B));
    }

    /// <summary>WCAG 2 contrast ratio between two colours, from 1 (same) to 21 (black on white).</summary>
    public static double Contrast(Rgb a, Rgb b)
    {
        var la = Luminance(a);
        var lb = Luminance(b);
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
    }

    /// <summary>White or black, whichever reads better on <paramref name="fill"/>; white wins ties, as Windows does.</summary>
    public static Rgb TextOn(Rgb fill)
    {
        return Contrast(Black, fill) > Contrast(White, fill) + 1.5 ? Black : White;
    }

    private static double Luminance(Rgb color)
    {
        static double Linear(byte channel)
        {
            var c = channel / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
    }
}
