using System.Windows;
using System.Windows.Input;
using OpenSteps.Core.Services;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace OpenSteps.App;

/// <summary>One text size offered in settings.</summary>
public sealed record TextSizeChoice(string Label, double Scale, bool IsCurrent);

/// <summary>
/// How big things are: the text size chosen in settings (every window), and the size of this bar,
/// which the user sets by dragging the grip in its bottom-right corner.
/// </summary>
public partial class MainWindow
{
    private bool _scalingBar;
    private Point _scaleStartPoint;
    private Size _scaleStartSize;
    private double _scaleStartValue = 1.0;

    // ---- Settings window and text size --------------------------------------------------------------------------

    private SettingsWindow? _settingsWindow;

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        if (_settingsWindow is { IsLoaded: true })
        {
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = new SettingsWindow(this) { Owner = this };
        _settingsWindow.Closed += (_, _) => _settingsWindow = null;
        _settingsWindow.Show();
    }

    internal IReadOnlyList<TextSizeChoice> GetTextSizeChoices()
    {
        var current = UiScale.NormalizeTextScale(_settings.TextScale);
        return UiScale.TextSizes
            .Select(size => new TextSizeChoice($"{size.Label} · {size.Scale:P0}", size.Scale, size.Scale == current))
            .ToList();
    }

    internal void SetTextScale(double scale)
    {
        if (scale == _settings.TextScale)
        {
            return;
        }

        _settings.TextScale = scale;
        TextSize.Apply(scale);
        KeepBarOnScreenAfterLayout();
        _ = SaveSettingsAsync();
    }

    // ---- Scaling the bar by its corner ---------------------------------------------------------------------------

    private void ApplyBarScale(double scale)
    {
        BarScale.ScaleX = scale;
        BarScale.ScaleY = scale;
    }

    private void ScaleGrip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _scalingBar = true;
        _scaleStartPoint = e.GetPosition(this);
        _scaleStartSize = new Size(ActualWidth, ActualHeight);
        _scaleStartValue = BarScale.ScaleX;
        ScaleGrip.CaptureMouse();
        e.Handled = true;
    }

    private void ScaleGrip_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_scalingBar)
        {
            return;
        }

        // The bar grows from its top-left corner, so positions relative to the window stay comparable. The pointer's
        // movement is projected onto the bar's diagonal, so the corner follows the pointer whichever way it moves.
        var point = e.GetPosition(this);
        var width = _scaleStartSize.Width;
        var height = _scaleStartSize.Height;
        var factor = ((width + point.X - _scaleStartPoint.X) * width + (height + point.Y - _scaleStartPoint.Y) * height)
            / (width * width + height * height);
        ApplyBarScale(UiScale.ClampBarScale(_scaleStartValue * factor));
    }

    private void ScaleGrip_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        ScaleGrip.ReleaseMouseCapture();
    }

    private void ScaleGrip_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if (!_scalingBar)
        {
            return;
        }

        _scalingBar = false;
        _settings.RecorderBarScale = BarScale.ScaleX;
        KeepBarOnScreenAfterLayout();
        _ = SaveSettingsAsync();
    }

    /// <summary>After the bar changes size, moves it back inside the screen it is on if it now sticks out.</summary>
    private void KeepBarOnScreenAfterLayout()
    {
        Dispatcher.BeginInvoke(() =>
        {
            UpdateLayout();
            var area = System.Windows.Forms.Screen.FromHandle(new System.Windows.Interop.WindowInteropHelper(this).Handle).WorkingArea;
            var toDips = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice ?? System.Windows.Media.Matrix.Identity;
            var topLeft = toDips.Transform(new Point(area.Left, area.Top));
            var bottomRight = toDips.Transform(new Point(area.Right, area.Bottom));
            Left = Math.Max(topLeft.X, Math.Min(Left, bottomRight.X - ActualWidth));
            Top = Math.Max(topLeft.Y, Math.Min(Top, bottomRight.Y - ActualHeight));
        }, System.Windows.Threading.DispatcherPriority.Loaded);
    }
}
