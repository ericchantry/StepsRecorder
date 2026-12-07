using System.Windows;
using System.Windows.Threading;
using OpenSteps.Capture;
using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.App;

public sealed record WaitStepChoice(string Label, int Seconds, bool IsCurrent);

/// <summary>
/// Scroll steps ("Scroll down in Excel") made from the mouse wheel, and wait steps ("Wait about 20 seconds") added
/// when nothing happens for a while between two steps.
/// </summary>
public partial class MainWindow
{
    private RecordedStep? _scrollStep;
    private IntPtr _scrollWindow;
    private int _scrollTotalDelta;
    private double _scrollLastOffset;
    private DispatcherTimer? _scrollSettleTimer;
    private (double Offset, DateTimeOffset At)? _lastActivity;
    private (double Offset, DateTimeOffset At, double Seconds)? _pendingWait;

    /// <summary>Forgets the scroll run and the last activity, at the start and end of a recording segment.</summary>
    private void ResetScrollAndWait()
    {
        _scrollSettleTimer?.Stop();
        _scrollStep = null;
        _lastActivity = null;
        _pendingWait = null;
    }

    /// <summary>Called for every click, key and wheel notch recorded: notes a long pause before it, for a wait step.</summary>
    private void NoteActivity(double offset, DateTimeOffset at)
    {
        if (_lastActivity is { } last && WaitSteps.ShouldAdd(offset - last.Offset, _settings.WaitStepSeconds))
        {
            _pendingWait = (last.Offset, last.At, offset - last.Offset);
        }

        if (_lastActivity is null || offset > _lastActivity.Value.Offset)
        {
            _lastActivity = (offset, at);
        }
    }

    /// <summary>Adds a step captured while recording, after a wait step when nothing happened for a while before it.</summary>
    private void AddRecordedStep(RecordedStep step)
    {
        if (_pendingWait is { } wait && _currentSegment is { } segment)
        {
            _pendingWait = null;
            var previous = Steps.LastOrDefault();
            var waitStep = new RecordedStep
            {
                // Dated from the start of the wait, so anything said during it describes the step after it.
                Timestamp = wait.At,
                Index = Steps.Count + 1,
                ActionType = StepActionType.Wait,
                WaitSeconds = Math.Round(wait.Seconds, 1),
                VideoSegment = segment.Number,
                VideoOffsetSeconds = Math.Round(wait.Offset, 2),
                WindowTitle = previous?.WindowTitle,
                ProcessName = previous?.ProcessName,
                ExecutablePath = previous?.ExecutablePath,
                VirtualScreenBounds = GetVirtualScreenBounds()
            };
            var title = _titleGenerator.GenerateWithReason(waitStep);
            waitStep.GeneratedTitle = title.Title;
            waitStep.GeneratedTitleReason = title.Reason;
            waitStep.UserTitle = title.Title;
            Steps.Add(waitStep);
        }

        Steps.Add(step);
    }

    /// <summary>
    /// Turns a wheel notch into a "Scroll down in …" step. Notches in the same window, in the same direction of travel
    /// and close together, with no other step in between, make one step; its screenshot is taken once the page settles.
    /// </summary>
    private void AddScrollNotch(PointerActivityEventArgs e, double offset, IntPtr window)
    {
        var horizontal = e.Kind == InputEventKind.HorizontalScroll;
        var delta = e.Delta ?? 0;
        var isNewStep = false;
        if (_scrollStep is { } current
            && ReferenceEquals(Steps.LastOrDefault(), current)
            && _scrollWindow == window
            && (current.ScrollDirection is "left" or "right") == horizontal
            && offset - _scrollLastOffset <= ScrollSteps.Gap.TotalSeconds)
        {
            _scrollTotalDelta += delta;
        }
        else
        {
            // Typing before the scroll keeps its own step and screenshot.
            _ = FinalizePendingTypingAsync();
            current = new RecordedStep
            {
                Index = Steps.Count + 1,
                ActionType = StepActionType.Scroll,
                ClickX = e.X,
                ClickY = e.Y,
                VirtualScreenBounds = GetVirtualScreenBounds(),
                ProcessDpiAwareness = _dpiAwarenessService.GetCurrentThreadAwareness()
            };
            StampStep(current, offset);
            try
            {
                ApplyActiveWindowMetadata(current, window, e.X, e.Y);
            }
            catch (Exception ex)
            {
                current.CaptureError = AppendError(current.CaptureError, $"Window metadata failed: {ex.Message}");
            }

            _ = ApplyPageAddressAsync(current, _addressReader.AddressAsync(window));
            _scrollStep = current;
            _scrollWindow = window;
            _scrollTotalDelta = delta;
            isNewStep = true;
        }

        _scrollLastOffset = offset;
        current.ScrollDirection = ScrollSteps.Direction(horizontal, _scrollTotalDelta, delta);
        current.ScrollNotches = ScrollSteps.Notches(_scrollTotalDelta);
        var title = _titleGenerator.GenerateWithReason(current);
        current.GeneratedTitle = title.Title;
        current.GeneratedTitleReason = title.Reason;
        current.UserTitle = title.Title;
        if (isNewStep)
        {
            AddRecordedStep(current);
            RenumberSteps();
            UpdateSessionSummary();
        }

        if (_scrollSettleTimer is null)
        {
            _scrollSettleTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
            _scrollSettleTimer.Tick += async (_, _) => await CaptureScrollScreenshotAsync();
        }

        _scrollSettleTimer.Stop();
        _scrollSettleTimer.Start();
    }

    /// <summary>The screenshot of a scroll step shows the page where the scrolling stopped.</summary>
    private async Task CaptureScrollScreenshotAsync()
    {
        _scrollSettleTimer?.Stop();
        if (_scrollStep is not { } step || !IsTimelineActive)
        {
            return;
        }

        await RefreshStepScreenshotAsync(step, "scroll", drawHighlight: false);
        RefreshStepViews();
        UpdateSessionSummary();
    }

    private void WaitStepChoice_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: WaitStepChoice choice } || choice.Seconds == _settings.WaitStepSeconds)
        {
            return;
        }

        _settings.WaitStepSeconds = choice.Seconds;
        _ = SaveSettingsAsync();
    }

    private IReadOnlyList<WaitStepChoice> GetWaitStepChoices()
    {
        return WaitSteps.Choices
            .Select(seconds => new WaitStepChoice(seconds == 0 ? "Off" : $"After {seconds} seconds", seconds, seconds == _settings.WaitStepSeconds))
            .ToList();
    }
}
