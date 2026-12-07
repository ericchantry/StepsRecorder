using System.Globalization;

namespace OpenSteps.Core.Services;

/// <summary>How big a single-file HTML guide will be, and whether that is too big to email.</summary>
public static class SingleFileSize
{
    /// <summary>Above this, many email systems refuse the attachment.</summary>
    public const long EmailLimitBytes = 20L * 1024 * 1024;

    /// <summary>The page text, styles and timeline around the screenshots and video.</summary>
    private const long PageBytes = 64 * 1024;

    /// <summary>The file size for this many bytes of screenshots and video: base64 makes 4 bytes of every 3.</summary>
    public static long Estimate(long mediaBytes)
    {
        return (mediaBytes + 2) / 3 * 4 + PageBytes;
    }

    /// <summary>A size as people read it: "Under 1 MB", "About 12 MB", "About 1.4 GB".</summary>
    public static string Describe(long bytes)
    {
        const double mb = 1024 * 1024;
        if (bytes < mb)
        {
            return "Under 1 MB";
        }

        return bytes < 1000 * mb
            ? string.Create(CultureInfo.InvariantCulture, $"About {Math.Round(bytes / mb):0} MB")
            : string.Create(CultureInfo.InvariantCulture, $"About {bytes / (1024 * mb):0.0} GB");
    }
}
