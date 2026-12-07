using System.Text.Json.Serialization;

namespace OpenSteps.Core.Models;

public sealed class RecordedStep
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public int Index { get; set; }

    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;

    public StepActionType ActionType { get; set; } = StepActionType.Click;

    public string? MouseButton { get; set; }

    public int ClickCount { get; set; } = 1;

    public string? DoubleClickDetectionReason { get; set; }

    public string? ScreenshotRelativePath { get; set; }

    public string? EditedScreenshotRelativePath { get; set; }

    [JsonIgnore]
    public string? ScreenshotPath { get; set; }

    [JsonIgnore]
    public string? EditedScreenshotPath { get; set; }

    /// <summary>Blur and circle edits, in the original screenshot's pixels.</summary>
    public List<RedactionRegion> Redactions { get; set; } = [];

    /// <summary>Boxes, arrows, highlights and numbered callouts, in the original screenshot's pixels.</summary>
    public List<ScreenshotAnnotation> Annotations { get; set; } = [];

    /// <summary>Part of the original screenshot to show, in its pixels; null shows all of it.</summary>
    public ScreenBounds? ScreenshotCrop { get; set; }

    /// <summary>
    /// 1 when the edits above are stored and the edited image is drawn from the untouched original.
    /// 0 for sessions edited by older versions, whose boxes and arrows exist only in the edited image.
    /// </summary>
    public int ScreenshotEditFormat { get; set; }

    /// <summary>Ticked in the step list for a bulk action (delete or merge). Not saved.</summary>
    [JsonIgnore]
    public bool IsSelected { get; set; }

    /// <summary>The step's title or description holds what is being searched for in the editor. Not saved.</summary>
    [JsonIgnore]
    public bool IsSearchMatch { get; set; }

    public bool HasRedactions => Redactions.Count > 0;

    /// <summary>True when the screenshot is shown with any edits (blur, annotations or crop).</summary>
    [JsonIgnore]
    public bool HasScreenshotEdits => Redactions.Count > 0
        || Annotations.Count > 0
        || ScreenshotCrop is not null
        || (ScreenshotEditFormat == 0 && !string.IsNullOrWhiteSpace(EditedScreenshotPath));

    /// <summary>Drops all screenshot edits, e.g. when the screenshot itself is replaced.</summary>
    public void ClearScreenshotEdits()
    {
        Redactions.Clear();
        Annotations.Clear();
        ScreenshotCrop = null;
        EditedScreenshotPath = null;
        EditedScreenshotRelativePath = null;
        ScreenshotEditFormat = 1;
    }

    [JsonIgnore]
    public string? EffectiveScreenshotPath
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(EditedScreenshotPath) && File.Exists(EditedScreenshotPath))
            {
                return EditedScreenshotPath;
            }

            return ScreenshotPath;
        }
    }

    public int ClickX { get; set; }

    public int ClickY { get; set; }

    public int? LocalClickX { get; set; }

    public int? LocalClickY { get; set; }

    public string? MonitorDeviceName { get; set; }

    public int? MonitorIndex { get; set; }

    public int? MonitorBoundsLeft { get; set; }

    public int? MonitorBoundsTop { get; set; }

    public int? MonitorBoundsRight { get; set; }

    public int? MonitorBoundsBottom { get; set; }

    public int? MonitorWidth { get; set; }

    public int? MonitorHeight { get; set; }

    public bool? IsPrimaryMonitor { get; set; }

    public uint? MonitorDpiX { get; set; }

    public uint? MonitorDpiY { get; set; }

    public ScreenshotCaptureMode ScreenshotCaptureMode { get; set; } = ScreenshotCaptureMode.MonitorContainingClick;

    public int? ScreenshotWidth { get; set; }

    public int? ScreenshotHeight { get; set; }

    public ScreenshotMode RequestedScreenshotMode { get; set; } = ScreenshotMode.FullDesktop;

    public ScreenshotMode ActualScreenshotMode { get; set; } = ScreenshotMode.FullDesktop;

    public bool UsedScreenshotFallback { get; set; }

    public string? ScreenshotError { get; set; }

    public int? CapturedBoundsLeft { get; set; }

    public int? CapturedBoundsTop { get; set; }

    public int? CapturedBoundsRight { get; set; }

    public int? CapturedBoundsBottom { get; set; }

    public string? BoundsSource { get; set; }

    public int? GlobalClickX { get; set; }

    public int? GlobalClickY { get; set; }

    public int? HighlightX { get; set; }

    public int? HighlightY { get; set; }

    public bool? HighlightWasInsideCapturedBounds { get; set; }

    [JsonIgnore]
    public IntPtr ActiveWindowHandle { get; set; }

    public string? WindowTitle { get; set; }

    public string? ProcessName { get; set; }

    public string? ExecutablePath { get; set; }

    public ScreenBounds? WindowBounds { get; set; }

    public string? ElementName { get; set; }

    public string? AutomationId { get; set; }

    public string? ControlType { get; set; }

    public string? ClassName { get; set; }

    public ScreenBounds? ElementBounds { get; set; }

    public string? ParentElementName { get; set; }

    /// <summary>Text read off the screen under the pointer, used to name the step when the app does not say what was clicked.</summary>
    public string? ScreenText { get; set; }

    public string GeneratedTitle { get; set; } = "Click";

    public string? UserTitle { get; set; }

    public string? UserDescription { get; set; }

    public string? CaptureError { get; set; }

    public bool ScreenshotCaptured { get; set; }

    public bool UiAutomationSucceeded { get; set; }

    public UiAutomationQuality UiAutomationQuality { get; set; } = UiAutomationQuality.UiAutomationFailed;

    public bool UsefulElementFound { get; set; }

    public string? RawElementDebug { get; set; }

    public string? ParentChainDebug { get; set; }

    public string? CandidateElementsDebug { get; set; }

    public string? GeneratedTitleReason { get; set; }

    public ScreenBounds? VirtualScreenBounds { get; set; }

    public bool? ClickInsideActiveWindowBounds { get; set; }

    public string? ProcessDpiAwareness { get; set; }

    public bool KeyboardInputDetected { get; set; }

    public int? KeyCount { get; set; }

    public string? SpecialKeyName { get; set; }

    public string? ShortcutName { get; set; }

    public bool IsSensitiveInput { get; set; }

    /// <summary>Password or sensitive fields covered in this step's screenshot when it was captured.</summary>
    public int SensitiveFieldsHidden { get; set; }

    public string? InputTargetName { get; set; }

    public string? InputTargetControlType { get; set; }

    public bool TypedCharactersStored { get; set; }

    /// <summary>Text typed during a text-entry step. Null when typed-text capture was off or the field was sensitive.</summary>
    public string? TypedText { get; set; }

    /// <summary>The web page the step happened on, when it happened in a browser. Secrets are taken out.</summary>
    public string? PageAddress { get; set; }

    /// <summary>Which way a scroll step went: "down", "up", "left" or "right".</summary>
    public string? ScrollDirection { get; set; }

    /// <summary>How many wheel notches a scroll step moved, in its direction.</summary>
    public int? ScrollNotches { get; set; }

    /// <summary>How long nothing happened, for a wait step.</summary>
    public double? WaitSeconds { get; set; }

    /// <summary>Recording segment this step belongs to, for jumping to the video. Null for manual steps.</summary>
    public int? VideoSegment { get; set; }

    /// <summary>Seconds from the start of <see cref="VideoSegment"/> when this step happened.</summary>
    public double? VideoOffsetSeconds { get; set; }

    [JsonIgnore]
    public bool HasVideoOffset => VideoSegment.HasValue && VideoOffsetSeconds.HasValue;

    [JsonIgnore]
    public string VideoOffsetLabel => VideoOffsetSeconds.HasValue ? Services.TimeFormat.Format(VideoOffsetSeconds.Value) : string.Empty;

    public string DisplayTitle => string.IsNullOrWhiteSpace(UserTitle) ? GeneratedTitle : UserTitle!;

    public string MetadataSummary
    {
        get
        {
            var lines = new List<string>
            {
                $"Click absolute: ({ClickX}, {ClickY})",
                $"Click local in screenshot: {FormatPoint(LocalClickX, LocalClickY)}",
                $"Detected monitor: {MonitorDeviceName ?? "(unknown)"}",
                $"Monitor index: {(MonitorIndex.HasValue ? MonitorIndex.Value.ToString() : "(unknown)")}",
                $"Primary monitor: {FormatBool(IsPrimaryMonitor)}",
                $"Monitor bounds: {FormatMonitorBounds()}",
                $"Monitor size: {FormatSize(MonitorWidth, MonitorHeight)}",
                $"Monitor DPI: {FormatDpi()}",
                $"Legacy capture mode: {ScreenshotCaptureMode}",
                $"Requested screenshot mode: {RequestedScreenshotMode}",
                $"Actual screenshot mode: {ActualScreenshotMode}",
                $"Fallback used: {(UsedScreenshotFallback ? "yes" : "no")}",
                $"Screenshot error: {ScreenshotError ?? "(none)"}",
                $"Bounds source: {BoundsSource ?? "(unknown)"}",
                $"Captured bounds: {FormatCaptureBounds()}",
                $"Global click coordinates: {FormatPoint(GlobalClickX, GlobalClickY)}",
                $"Highlight coordinates: {FormatPoint(HighlightX, HighlightY)}",
                $"Highlight inside captured bounds: {FormatBool(HighlightWasInsideCapturedBounds)}",
                $"Action type: {ActionType}",
                $"Mouse button: {MouseButton ?? "(unknown)"}",
                $"Click count: {ClickCount}",
                $"Double-click detection: {DoubleClickDetectionReason ?? "(none)"}",
                $"Keyboard input detected: {(KeyboardInputDetected ? "yes" : "no")}",
                $"Key count: {(KeyCount.HasValue ? KeyCount.Value.ToString() : "(not stored)")}",
                $"Special key: {SpecialKeyName ?? "(none)"}",
                $"Shortcut: {ShortcutName ?? "(none)"}",
                $"Input target: {InputTargetName ?? "(unknown)"}",
                $"Input target control: {InputTargetControlType ?? "(unknown)"}",
                $"Sensitive input: {(IsSensitiveInput ? "yes" : "no")}",
                $"Typed characters stored: {(TypedCharactersStored ? "yes" : "no")}",
                $"Video position: {(HasVideoOffset ? $"segment {VideoSegment}, {VideoOffsetLabel}" : "(none)")}",
                $"Page address: {PageAddress ?? "(none)"}",
                $"Virtual screen: {FormatBounds(VirtualScreenBounds)}",
                $"Screenshot size: {FormatSize(ScreenshotWidth, ScreenshotHeight)}",
                $"Active window bounds: {FormatBounds(WindowBounds)}",
                $"Click inside active window: {FormatBool(ClickInsideActiveWindowBounds)}",
                $"Process DPI awareness: {ProcessDpiAwareness ?? "(unknown)"}",
                $"Screenshot captured: {(ScreenshotCaptured ? "yes" : "no")}",
                $"Edited screenshot: {EditedScreenshotPath ?? "(none)"}",
                $"Redactions: {Redactions.Count}",
                $"UI Automation status: {UiAutomationQuality}",
                $"UI Automation returned element: {(UiAutomationSucceeded ? "yes" : "no")}",
                $"Useful element found: {(UsefulElementFound ? "yes" : "no")}",
                $"Screenshot: {ScreenshotPath ?? "(none)"}",
                $"Window: {WindowTitle ?? "(unknown)"}",
                $"Process: {ProcessName ?? "(unknown)"}",
                $"Element: {ElementName ?? "(unknown)"}",
                $"Control: {ControlType ?? "(unknown)"}",
                $"AutomationId: {AutomationId ?? "(none)"}",
                $"Class: {ClassName ?? "(none)"}",
                $"Element bounds: {FormatBounds(ElementBounds)}",
                $"Text under pointer: {ScreenText ?? "(none)"}",
                $"Generated title reason: {GeneratedTitleReason ?? "(unknown)"}"
            };

            if (!string.IsNullOrWhiteSpace(ParentElementName))
            {
                lines.Add($"Parent: {ParentElementName}");
            }

            if (!string.IsNullOrWhiteSpace(RawElementDebug))
            {
                lines.Add("");
                lines.Add("Raw element:");
                lines.Add(RawElementDebug);
            }

            if (!string.IsNullOrWhiteSpace(ParentChainDebug))
            {
                lines.Add("");
                lines.Add("Parent chain:");
                lines.Add(ParentChainDebug);
            }

            if (!string.IsNullOrWhiteSpace(CandidateElementsDebug))
            {
                lines.Add("");
                lines.Add("Candidate child elements:");
                lines.Add(CandidateElementsDebug);
            }

            if (!string.IsNullOrWhiteSpace(CaptureError))
            {
                lines.Add($"Error: {CaptureError}");
            }

            return string.Join(Environment.NewLine, lines);
        }
    }

    private static string FormatBounds(ScreenBounds? bounds)
    {
        return bounds is { } value
            ? $"({value.X}, {value.Y}) {value.Width}x{value.Height}"
            : "(unknown)";
    }

    private string FormatMonitorBounds()
    {
        return MonitorBoundsLeft.HasValue
            && MonitorBoundsTop.HasValue
            && MonitorBoundsRight.HasValue
            && MonitorBoundsBottom.HasValue
            ? $"left={MonitorBoundsLeft}, top={MonitorBoundsTop}, right={MonitorBoundsRight}, bottom={MonitorBoundsBottom}"
            : "(unknown)";
    }

    private string FormatCaptureBounds()
    {
        return CapturedBoundsLeft.HasValue
            && CapturedBoundsTop.HasValue
            && CapturedBoundsRight.HasValue
            && CapturedBoundsBottom.HasValue
            ? $"left={CapturedBoundsLeft}, top={CapturedBoundsTop}, right={CapturedBoundsRight}, bottom={CapturedBoundsBottom}"
            : "(unknown)";
    }

    private static string FormatPoint(int? x, int? y)
    {
        return x.HasValue && y.HasValue ? $"({x}, {y})" : "(unknown)";
    }

    private static string FormatSize(int? width, int? height)
    {
        return width.HasValue && height.HasValue ? $"{width}x{height}" : "(unknown)";
    }

    private string FormatDpi()
    {
        return MonitorDpiX.HasValue && MonitorDpiY.HasValue ? $"{MonitorDpiX}x{MonitorDpiY}" : "(unknown)";
    }

    private static string FormatBool(bool? value)
    {
        return value.HasValue ? (value.Value ? "yes" : "no") : "(unknown)";
    }
}
