using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.App;

/// <summary>"Crop to click": in one click, show just the area of a step's screenshot around the click.</summary>
public partial class MainWindow
{
    internal async Task CropToClickFromEditorAsync(IReadOnlyList<RecordedStep> steps)
    {
        var crops = new List<(RecordedStep Step, ScreenBounds Crop)>();
        foreach (var step in steps)
        {
            if (ClickCropFor(step) is { } crop && crop != step.ScreenshotCrop)
            {
                crops.Add((step, crop));
            }
        }

        if (crops.Count == 0)
        {
            System.Windows.MessageBox.Show(
                _editorWindow,
                steps.Count == 1
                    ? "There's nothing to crop. The screenshot already shows just the area around the click, or OpenSteps doesn't know where the click was in it (for example, a pasted screenshot)."
                    : "There's nothing to crop. The screenshots already show just the area around the click, or OpenSteps doesn't know where the click was in them.",
                "OpenSteps",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        RecordEdit(crops.Count == 1 ? "crop to click" : "crop to clicks");
        System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
        try
        {
            foreach (var (step, crop) in crops)
            {
                RenderStepScreenshot(step, step.Redactions, step.Annotations, crop);
            }
        }
        finally
        {
            System.Windows.Input.Mouse.OverrideCursor = null;
        }

        RefreshStepViews();
        await SaveSessionAsync(showMessage: false);
    }

    /// <summary>The crop "Crop to click" gives a step's screenshot, or null when there is nothing to crop.</summary>
    private static ScreenBounds? ClickCropFor(RecordedStep step)
    {
        // Older edits are drawn into their image and would be lost by redrawing it from the original.
        var legacy = step.ScreenshotEditFormat == 0 && !string.IsNullOrWhiteSpace(step.EditedScreenshotPath) && File.Exists(step.EditedScreenshotPath);
        if (legacy || string.IsNullOrWhiteSpace(step.ScreenshotPath) || !File.Exists(step.ScreenshotPath))
        {
            return null;
        }

        try
        {
            using var stream = File.OpenRead(step.ScreenshotPath);
            var frame = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
            return ScreenshotEditing.CropAroundClick(step, frame.PixelWidth, frame.PixelHeight);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Undo and redo: redraws a step's screenshot with the crop it had, keeping its other edits.</summary>
    private void RestoreCrop(RecordedStep step, ScreenBounds? crop)
    {
        if (string.IsNullOrWhiteSpace(step.ScreenshotPath) || !File.Exists(step.ScreenshotPath))
        {
            step.ScreenshotCrop = crop;
            return;
        }

        RenderStepScreenshot(step, step.Redactions, step.Annotations, crop);
    }
}
