namespace OpenSteps.Core.Models;

public sealed class AppSettings
{
    public ScreenshotMode ScreenshotMode { get; set; } = ScreenshotMode.FullDesktop;

    /// <summary>Windows device name (e.g. \\.\DISPLAY2) of the monitor to record when <see cref="ScreenshotMode"/> is Monitor.</summary>
    public string? CaptureMonitorDeviceName { get; set; }

    /// <summary>Title of the window to record when <see cref="ScreenshotMode"/> is Window, used to find it again next time.</summary>
    public string? CaptureWindowTitle { get; set; }

    /// <summary>Process name of the window to record when <see cref="ScreenshotMode"/> is Window.</summary>
    public string? CaptureWindowProcessName { get; set; }

    /// <summary>Light, dark, or whatever Windows is set to.</summary>
    public AppThemePreference Theme { get; set; } = AppThemePreference.System;

    /// <summary>Size of the text in every OpenSteps window, as a multiple of the normal size (see <see cref="Services.UiScale"/>).</summary>
    public double TextScale { get; set; } = 1.0;

    /// <summary>Size of the recorder bar, set by dragging its corner, as a multiple of the normal size.</summary>
    public double RecorderBarScale { get; set; } = 1.0;

    /// <summary>Screen area (physical pixels) to record when <see cref="ScreenshotMode"/> is Region.</summary>
    public ScreenBounds? CaptureRegion { get; set; }

    /// <summary>Draw a soft halo around the mouse pointer in the video so it is easy to follow.</summary>
    public bool HighlightCursor { get; set; } = true;

    /// <summary>Record a full-session MP4 alongside the screenshots.</summary>
    public bool RecordVideo { get; set; } = true;

    /// <summary>Store the characters typed (password fields are always masked).</summary>
    public bool CaptureTypedText { get; set; } = true;

    /// <summary>Add a "Wait" step when nothing happens for this many seconds between steps. 0 turns it off.</summary>
    public int WaitStepSeconds { get; set; } = Services.WaitSteps.DefaultSeconds;

    /// <summary>Turn what is said while recording into step descriptions (offline, text only).</summary>
    public bool VoiceNotes { get; set; }

    public int VideoFramesPerSecond { get; set; } = 10;

    /// <summary>Look once a day for a newer OpenSteps on the project's releases page.</summary>
    public bool CheckForUpdates { get; set; } = true;

    /// <summary>When the releases page was last looked at, so the check happens once a day and no more.</summary>
    public DateTimeOffset? LastUpdateCheck { get; set; }

    /// <summary>A version the user asked not to be told about again ("0.6.0"), or null.</summary>
    public string? SkippedUpdateVersion { get; set; }

    /// <summary>Offer pre-release versions too. Off unless someone turns it on in settings.json.</summary>
    public bool IncludePrereleaseUpdates { get; set; }
}
