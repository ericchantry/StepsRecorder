using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace OpenSteps.App;

public partial class SessionEditorWindow : Window
{
    private readonly MainWindow _controller;
    private readonly DispatcherTimer _autosaveTimer;
    private bool _updatingTitle;

    public SessionEditorWindow(MainWindow controller)
    {
        _controller = controller;
        _autosaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
        _autosaveTimer.Tick += async (_, _) =>
        {
            _autosaveTimer.Stop();
            await _controller.AutosaveSessionFromEditorAsync();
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
        UpdateSelectionBar();
    }

    private async void Undo_Click(object sender, RoutedEventArgs e)
    {
        await _controller.UndoFromEditorAsync();
        UpdateSelectionBar();
    }

    private async void Redo_Click(object sender, RoutedEventArgs e)
    {
        await _controller.RedoFromEditorAsync();
        UpdateSelectionBar();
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
