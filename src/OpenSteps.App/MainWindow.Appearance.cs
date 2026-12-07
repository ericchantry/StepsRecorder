using System.Windows;
using System.Windows.Input;
using OpenSteps.Core.Services;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace OpenSteps.App;

/// <summary>One text size offered in the settings panel.</summary>
public sealed record TextSizeChoice(string Label, double Scale, bool IsCurrent);

/// <summary>
/// How big things are: the text size chosen in the settings panel (every window), and the size of this bar,
/// which the user sets by dragging the grip in its bottom-right corner.
/// </summary>
public partial class MainWindow
{
    private bool _scalingBar;
    private Point _scaleStartPoint;
    private Size _scaleStartSize;
    private double _scaleStartValue = 1.0;

    // ---- Settings panel and text size ---------------------------------------------------------------------------

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var current = UiScale.NormalizeTextScale(_settings.TextScale);
        TextSizeList.ItemsSource = UiScale.TextSizes
            .Select(size => new TextSizeChoice($"{size.Label} · {size.Scale:P0}", size.Scale, size.Scale == current))
            .ToList();
        WaitStepList.ItemsSource = GetWaitStepChoices();
        SettingsPopup.IsOpen = true;
    }

    /// <summary>Moves keyboard focus into the panel, onto the current text size, so it can be used without a mouse.</summary>
    private void SettingsPopup_Opened(object? sender, EventArgs e)
    {
        foreach (var item in TextSizeList.Items)
        {
            if (item is TextSizeChoice { IsCurrent: true }
                && TextSizeList.ItemContainerGenerator.ContainerFromItem(item) is System.Windows.Controls.ContentPresenter presenter
                && System.Windows.Media.VisualTreeHelper.GetChildrenCount(presenter) > 0
                && System.Windows.Media.VisualTreeHelper.GetChild(presenter, 0) is System.Windows.Controls.RadioButton radio)
            {
                radio.Focus();
                return;
            }
        }

        SettingsPopup.Child.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
    }

    /// <summary>Esc closes the panel and puts focus back on the settings button.</summary>
    private void SettingsPopup_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape)
        {
            return;
        }

        e.Handled = true;
        SettingsPopup.IsOpen = false;
        SettingsButton.Focus();
    }

    private void TextSizeChoice_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: TextSizeChoice choice } || choice.Scale == _settings.TextScale)
        {
            return;
        }

        _settings.TextScale = choice.Scale;
        TextSize.Apply(choice.Scale);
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
