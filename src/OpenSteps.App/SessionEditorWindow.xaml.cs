using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using OpenSteps.Core.Services;

namespace OpenSteps.App;

public partial class SessionEditorWindow : Window
{
    private readonly MainWindow _controller;
    private readonly DispatcherTimer _autosaveTimer;
    private readonly DispatcherTimer _findTimer;
    private bool _updatingTitle;
    private IReadOnlyList<StepMatch> _matches = [];
    private int _matchIndex = -1;
    private System.Windows.Controls.TextBox? _shownMatchBox;
    private bool _enterReplaces;

    public SessionEditorWindow(MainWindow controller)
    {
        _controller = controller;
        _autosaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
        _autosaveTimer.Tick += async (_, _) =>
        {
            _autosaveTimer.Stop();
            await _controller.AutosaveSessionFromEditorAsync();
        };
        _findTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        _findTimer.Tick += (_, _) =>
        {
            _findTimer.Stop();
            UpdateMatches(refresh: true);
        };
        InitializeComponent();
        DataContext = controller;
        Closing += SessionEditorWindow_Closing;
    }

    public string SessionTitle
    {
        get => SessionTitleBox.Text;
        set
        {
            _updatingTitle = true;
            SessionTitleBox.Text = value;
            _updatingTitle = false;
        }
    }

    public void SetSummary(string summary)
    {
    }

    public void RefreshSteps()
    {
        StepsList.Items.Refresh();
        var hasSteps = _controller.Steps.Count > 0;
        EmptyState.Visibility = hasSteps ? Visibility.Collapsed : Visibility.Visible;
        StepsList.Visibility = hasSteps ? Visibility.Visible : Visibility.Collapsed;
        UpdateSelectionBar();
    }

    private void UpdateSelectionBar()
    {
        var count = _controller.SelectedSteps.Count;
        SelectionBar.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
        SelectionText.Text = count == 1 ? "1 step selected" : $"{count} steps selected";
        MergeSelectedButton.IsEnabled = count >= 2;
    }

    private void StepSelection_Click(object sender, RoutedEventArgs e)
    {
        UpdateSelectionBar();
    }

    private async void MergeSelected_Click(object sender, RoutedEventArgs e)
    {
        await _controller.MergeSelectedStepsFromEditorAsync();
        UpdateSelectionBar();
    }

    private async void CropToClick_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: OpenSteps.Core.Models.RecordedStep step })
        {
            await _controller.CropToClickFromEditorAsync([step]);
        }
    }

    private async void CropSelectedToClick_Click(object sender, RoutedEventArgs e)
    {
        await _controller.CropToClickFromEditorAsync(_controller.SelectedSteps);
    }

    private async void DeleteSelected_Click(object sender, RoutedEventArgs e)
    {
        await _controller.DeleteSelectedStepsFromEditorAsync();
        UpdateSelectionBar();
    }

    private void ClearSelection_Click(object sender, RoutedEventArgs e)
    {
        _controller.ClearStepSelectionFromEditor();
    }

    private async void DuplicateStep_Click(object sender, RoutedEventArgs e)
    {
        await _controller.DuplicateStepFromEditorAsync(sender);
    }

    private async void BackToRecorder_Click(object sender, RoutedEventArgs e)
    {
        await _controller.ReturnToRecorderFromEditorAsync();
    }

    private async void RecordMore_Click(object sender, RoutedEventArgs e)
    {
        await _controller.StartRecordingFromEditorAsync();
    }

    private async void SaveSession_Click(object sender, RoutedEventArgs e)
    {
        await _controller.SaveSessionFromEditorAsync();
    }

    private async void ExportMarkdown_Click(object sender, RoutedEventArgs e)
    {
        await _controller.ExportMarkdownFromEditorAsync();
    }

    private void ReviewRecording_Click(object sender, RoutedEventArgs e)
    {
        _controller.OpenRecordingReviewFromEditor(null);
    }

    private void JumpToVideo_Click(object sender, RoutedEventArgs e)
    {
        _controller.OpenRecordingReviewFromEditor((sender as FrameworkElement)?.DataContext as OpenSteps.Core.Models.RecordedStep);
    }

    private void ViewScreenshot_Click(object sender, RoutedEventArgs e)
    {
        _controller.ViewScreenshotFromEditor(sender);
    }

    private async void EditScreenshot_Click(object sender, RoutedEventArgs e)
    {
        await _controller.EditScreenshotFromEditorAsync(sender);
    }

    private async void CaptureStepScreenshot_Click(object sender, RoutedEventArgs e)
    {
        await _controller.CaptureScreenshotForStepFromEditorAsync(sender);
    }

    private async void ImportScreenshot_Click(object sender, RoutedEventArgs e)
    {
        await _controller.ImportScreenshotForStepFromEditorAsync(sender);
    }

    private async void PasteScreenshot_Click(object sender, RoutedEventArgs e)
    {
        await _controller.PasteScreenshotForStepFromEditorAsync(sender);
    }

    private void MoveStepUp_Click(object sender, RoutedEventArgs e)
    {
        _controller.MoveStepUpFromEditor(sender);
    }

    private async void InsertManualStepBelow_Click(object sender, RoutedEventArgs e)
    {
        await _controller.InsertManualStepBelowFromEditorAsync(sender);
    }

    private void MoveStepDown_Click(object sender, RoutedEventArgs e)
    {
        _controller.MoveStepDownFromEditor(sender);
    }

    private void DeleteStep_Click(object sender, RoutedEventArgs e)
    {
        _controller.DeleteStepFromEditor(sender);
    }

    private void OpenPageAddress_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkContentElement { DataContext: OpenSteps.Core.Models.RecordedStep { PageAddress: { } address } }
            && Uri.TryCreate(address, UriKind.Absolute, out var uri)
            && uri.Scheme is "http" or "https" or "file")
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        }
    }

    private async void RemovePageAddress_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: OpenSteps.Core.Models.RecordedStep step })
        {
            await _controller.RemovePageAddressFromEditorAsync(step);
        }
    }

    /// <summary>
    /// Ctrl+Z and Ctrl+Y (or Ctrl+Shift+Z) undo and redo changes to the guide. In a text box they first undo its own
    /// typing, as usual, and reach the guide's history when the box has nothing left to undo.
    /// </summary>
    private async void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        var modifiers = System.Windows.Input.Keyboard.Modifiers;
        if (modifiers == System.Windows.Input.ModifierKeys.Control && e.Key is System.Windows.Input.Key.F or System.Windows.Input.Key.H)
        {
            e.Handled = true;
            OpenFind(replace: e.Key == System.Windows.Input.Key.H);
            return;
        }

        if (e.Key == System.Windows.Input.Key.Escape && FindBar.Visibility == Visibility.Visible)
        {
            e.Handled = true;
            CloseFind();
            return;
        }

        // F3 / Shift+F3 go through the matches. Enter, while a match is selected in its step, goes on to the next one,
        // or after Replace, replaces it too.
        if (FindBar.Visibility == Visibility.Visible && e.Key == System.Windows.Input.Key.F3)
        {
            e.Handled = true;
            _enterReplaces = false;
            GoToMatch(modifiers == System.Windows.Input.ModifierKeys.Shift ? -1 : 1);
            return;
        }

        if (FindBar.Visibility == Visibility.Visible
            && e.Key == System.Windows.Input.Key.Enter
            && _shownMatchBox is { IsKeyboardFocused: true, SelectionLength: > 0 })
        {
            e.Handled = true;
            if (_enterReplaces)
            {
                await ReplaceOneAsync();
            }
            else
            {
                GoToMatch(modifiers == System.Windows.Input.ModifierKeys.Shift ? -1 : 1);
            }

            return;
        }

        var undo = e.Key == System.Windows.Input.Key.Z && modifiers == System.Windows.Input.ModifierKeys.Control;
        var redo = (e.Key == System.Windows.Input.Key.Y && modifiers == System.Windows.Input.ModifierKeys.Control)
            || (e.Key == System.Windows.Input.Key.Z && modifiers == (System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift));
        if (!undo && !redo)
        {
            return;
        }

        if (System.Windows.Input.Keyboard.FocusedElement is System.Windows.Controls.TextBox box && (undo ? box.CanUndo : box.CanRedo))
        {
            return;
        }

        e.Handled = true;
        await (undo ? _controller.UndoFromEditorAsync() : _controller.RedoFromEditorAsync());
        AfterUndoOrRedo();
    }

    private async void Undo_Click(object sender, RoutedEventArgs e)
    {
        await _controller.UndoFromEditorAsync();
        AfterUndoOrRedo();
    }

    private async void Redo_Click(object sender, RoutedEventArgs e)
    {
        await _controller.RedoFromEditorAsync();
        AfterUndoOrRedo();
    }

    private void AfterUndoOrRedo()
    {
        UpdateSelectionBar();
        if (FindBar.Visibility == Visibility.Visible)
        {
            UpdateMatches(refresh: true);
        }
    }

    // ---- Find and replace -----------------------------------------------------------------------------------------

    private void OpenFind_Click(object sender, RoutedEventArgs e)
    {
        OpenFind(replace: false);
    }

    private void OpenFind(bool replace)
    {
        FindBar.Visibility = Visibility.Visible;
        var box = replace && FindBox.Text.Length > 0 ? ReplaceBox : FindBox;
        box.Focus();
        box.SelectAll();
        UpdateMatches(refresh: true);
    }

    private void CloseFind_Click(object sender, RoutedEventArgs e)
    {
        CloseFind();
    }

    private void CloseFind()
    {
        FindBar.Visibility = Visibility.Collapsed;
        _matches = [];
        _matchIndex = -1;
        _shownMatchBox = null;
        foreach (var step in _controller.Steps)
        {
            step.IsSearchMatch = false;
        }

        RefreshSteps();
    }

    private void FindBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _findTimer.Stop();
        _findTimer.Start();
    }

    private void MatchCase_Changed(object sender, RoutedEventArgs e)
    {
        if (IsLoaded)
        {
            UpdateMatches(refresh: true);
        }
    }

    private void FindBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter)
        {
            e.Handled = true;
            _enterReplaces = false;
            var direction = System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Shift ? -1 : 1;
            if (_findTimer.IsEnabled)
            {
                // Still finding what was just typed: find now, and show the match once the steps are redrawn.
                _findTimer.Stop();
                UpdateMatches(refresh: true);
                Dispatcher.InvokeAsync(() => GoToMatch(direction), DispatcherPriority.Loaded);
                return;
            }

            GoToMatch(direction);
        }
    }

    private async void ReplaceBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter)
        {
            e.Handled = true;
            _enterReplaces = true;
            await ReplaceOneAsync();
        }
    }

    private void FindNext_Click(object sender, RoutedEventArgs e)
    {
        _enterReplaces = false;
        GoToMatch(1);
    }

    private void FindPrevious_Click(object sender, RoutedEventArgs e)
    {
        _enterReplaces = false;
        GoToMatch(-1);
    }

    private async void ReplaceOne_Click(object sender, RoutedEventArgs e)
    {
        _enterReplaces = true;
        await ReplaceOneAsync();
    }

    private async void ReplaceAll_Click(object sender, RoutedEventArgs e)
    {
        var count = await _controller.ReplaceAllFromEditorAsync(FindBox.Text, ReplaceBox.Text, MatchCaseBox.IsChecked == true);
        UpdateMatches(refresh: true);
        FindCount.Text = count switch
        {
            0 => "No matches",
            1 => "Replaced 1 match",
            _ => $"Replaced {count} matches"
        };
    }

    /// <summary>Finds again and outlines the steps that hold the text. With <paramref name="refresh"/> off only the count changes.</summary>
    private void UpdateMatches(bool refresh)
    {
        _matches = FindBar.Visibility == Visibility.Visible
            ? StepSearch.Find(_controller.Steps, FindBox.Text, MatchCaseBox.IsChecked == true)
            : [];
        _matchIndex = -1;
        _shownMatchBox = null;
        if (refresh)
        {
            var matched = _matches.Select(match => match.Step).ToHashSet();
            foreach (var step in _controller.Steps)
            {
                step.IsSearchMatch = matched.Contains(step);
            }

            RefreshSteps();
        }

        UpdateFindCount();
    }

    private void UpdateFindCount()
    {
        FindCount.Text = FindBox.Text.Length == 0
            ? string.Empty
            : _matches.Count == 0
                ? "No matches"
                : _matchIndex >= 0
                    ? $"{_matchIndex + 1} of {_matches.Count}"
                    : _matches.Count == 1 ? "1 match" : $"{_matches.Count} matches";
    }

    private void GoToMatch(int direction)
    {
        if (_matches.Count == 0)
        {
            return;
        }

        _matchIndex = _matchIndex < 0
            ? (direction > 0 ? 0 : _matches.Count - 1)
            : (_matchIndex + direction + _matches.Count) % _matches.Count;
        ShowMatch(_matches[_matchIndex]);
        UpdateFindCount();
    }

    /// <summary>Scrolls to the match and selects it in its box, ready to read or to type over.</summary>
    private void ShowMatch(StepMatch match)
    {
        _shownMatchBox?.Select(0, 0);
        _shownMatchBox = null;
        if (StepsList.ItemContainerGenerator.ContainerFromItem(match.Step) is not FrameworkElement container)
        {
            return;
        }

        container.BringIntoView();
        var name = match.Field == StepTextField.Title ? "Step title" : "Step description";
        if (FindNamedTextBox(container, name) is { } box)
        {
            box.Focus();
            box.Select(match.Start, match.Length);
            box.BringIntoView();
            _shownMatchBox = box;
        }
    }

    /// <summary>Replaces the match being shown and moves on to the next; the first press just shows the first match.</summary>
    private async Task ReplaceOneAsync()
    {
        if (_matchIndex < 0 || _matchIndex >= _matches.Count)
        {
            GoToMatch(1);
            return;
        }

        var replaced = _matches[_matchIndex];
        var replacement = ReplaceBox.Text;
        var done = await _controller.ReplaceFromEditorAsync(replaced, FindBox.Text, replacement, MatchCaseBox.IsChecked == true);
        UpdateMatches(refresh: true);
        if (!done || _matches.Count == 0)
        {
            return;
        }

        // The next match is the first one after the replaced text, going round to the start.
        var steps = _controller.Steps;
        var after = (steps.IndexOf(replaced.Step), (int)replaced.Field, replaced.Start + replacement.Length - 1);
        var next = _matches.ToList().FindIndex(match => (steps.IndexOf(match.Step), (int)match.Field, match.Start).CompareTo(after) > 0);
        var target = next < 0 ? 0 : next;
        await Dispatcher.InvokeAsync(() =>
        {
            _matchIndex = target;
            ShowMatch(_matches[target]);
            UpdateFindCount();
        }, DispatcherPriority.Loaded);
    }

    private static System.Windows.Controls.TextBox? FindNamedTextBox(DependencyObject root, string name)
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if (child is System.Windows.Controls.TextBox box && System.Windows.Automation.AutomationProperties.GetName(box) == name)
            {
                return box;
            }

            if (FindNamedTextBox(child, name) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    private void TextEdit_GotFocus(object sender, RoutedEventArgs e)
    {
        _controller.BeginTextEditFromEditor();
    }

    private void SessionTitleBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_updatingTitle)
        {
            _controller.SetSessionTitleFromEditor(SessionTitleBox.Text);
            ScheduleAutosave();
        }
    }

    private void StepTextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsLoaded)
        {
            ScheduleAutosave();
        }

        // Typing in a step while the find bar is open keeps its count right.
        if (FindBar.Visibility == Visibility.Visible && sender is UIElement { IsKeyboardFocusWithin: true })
        {
            UpdateMatches(refresh: false);
        }
    }

    private void ScheduleAutosave()
    {
        _autosaveTimer.Stop();
        _autosaveTimer.Start();
    }

    private async void TextEdit_LostFocus(object sender, RoutedEventArgs e)
    {
        _controller.EndTextEditFromEditor();
        _autosaveTimer.Stop();
        await _controller.AutosaveSessionFromEditorAsync();
    }

    private void SessionEditorWindow_Closing(object? sender, CancelEventArgs e)
    {
        _autosaveTimer.Stop();
        _controller.EditorWindowClosed(this);
    }
}
