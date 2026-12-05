using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;
using OpenSteps.Core.Models;
using OpenSteps.Core.Services;
using WpfColor = System.Windows.Media.Color;

namespace OpenSteps.App;

public enum AppTheme
{
    Light,
    Dark,
    HighContrast
}

/// <summary>
/// Applies the light, dark or high-contrast colours by replacing the colour brushes in the application resources
/// (every window uses them through DynamicResource, so open windows update at once). "Match Windows" follows the
/// Windows app mode, and Windows high contrast always wins so the app respects the user's contrast theme.
/// <para>
/// The light and dark palettes follow Windows 11: neutral greys, the user's Windows accent colour for primary
/// buttons, ticks and focus, and on Windows 11 the Mica material behind ordinary windows.
/// </para>
/// </summary>
public static class ThemeManager
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;
    private const int DWMSBT_NONE = 1;
    private const int DWMSBT_MAINWINDOW = 2;

    private static AppThemePreference _preference = AppThemePreference.System;
    private static bool _watching;

    public static AppTheme Current { get; private set; } = AppTheme.Light;

    public static event EventHandler? ThemeChanged;

    /// <summary>Windows 11 2022 Update or later, which can put the Mica material behind a window.</summary>
    public static bool MicaSupported { get; } = Environment.OSVersion.Version.Build >= 22621;

    /// <summary>Mica is used in the light and dark themes; high contrast keeps solid colours.</summary>
    private static bool UsesMica => MicaSupported && Current != AppTheme.HighContrast;

    /// <summary>The theme a preference resolves to right now.</summary>
    public static AppTheme Resolve(AppThemePreference preference, bool windowsHighContrast, bool windowsUsesLightApps)
    {
        if (windowsHighContrast)
        {
            return AppTheme.HighContrast;
        }

        return preference switch
        {
            AppThemePreference.Light => AppTheme.Light,
            AppThemePreference.Dark => AppTheme.Dark,
            _ => windowsUsesLightApps ? AppTheme.Light : AppTheme.Dark
        };
    }

    public static void Apply(AppThemePreference preference)
    {
        _preference = preference;
        WatchWindows();
        var theme = Resolve(preference, SystemParameters.HighContrast, WindowsUsesLightApps());
        Current = theme;
        var palette = GetPalette(theme);
        var resources = System.Windows.Application.Current.Resources;
        foreach (var (key, color) in palette)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            resources[key] = brush;
        }

        // Windows 11 controls are a shade darker along the bottom edge; text fields have a stronger line there.
        resources["ControlElevationBorderBrush"] = BottomEdgeBrush(palette["ControlStrokeBrush"], palette["ControlStrokeSecondaryBrush"], 3, 0.33);
        resources["TextControlElevationBorderBrush"] = BottomEdgeBrush(palette["ControlStrokeBrush"], palette["BorderEmphasisBrush"], 2, 1.0);

        foreach (Window window in System.Windows.Application.Current.Windows)
        {
            ApplyTitleBar(window);
        }

        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    /// <summary>Makes the window's title bar dark or light to match the theme, and puts Mica behind ordinary windows.</summary>
    public static void ApplyTitleBar(Window window)
    {
        try
        {
            var handle = new WindowInteropHelper(window).Handle;
            if (handle == IntPtr.Zero)
            {
                return;
            }

            var dark = Current == AppTheme.Dark ? 1 : 0;
            _ = DwmSetWindowAttribute(handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
            ApplyBackdrop(window, handle);
        }
        catch
        {
            // Older Windows builds don't support dark title bars or Mica.
        }
    }

    /// <summary>
    /// Mica shows through wherever a window paints nothing, so the window and its HWND are made transparent and the
    /// frame is extended over the whole client area. Borderless and see-through windows (the recorder bars, prompts)
    /// draw their own rounded panel and are left alone.
    /// </summary>
    private static void ApplyBackdrop(Window window, IntPtr handle)
    {
        if (!MicaSupported || window.WindowStyle == WindowStyle.None || window.AllowsTransparency)
        {
            return;
        }

        var source = HwndSource.FromHwnd(handle);
        var mica = UsesMica;
        if (source?.CompositionTarget is { } target)
        {
            target.BackgroundColor = mica ? Colors.Transparent : System.Windows.SystemColors.WindowColor;
        }

        var margins = mica ? new Margins(-1) : new Margins(0);
        _ = DwmExtendFrameIntoClientArea(handle, ref margins);
        var backdrop = mica ? DWMSBT_MAINWINDOW : DWMSBT_NONE;
        _ = DwmSetWindowAttribute(handle, DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int));
    }

    public static IReadOnlyDictionary<string, WpfColor> GetPalette(AppTheme theme)
    {
        return theme switch
        {
            AppTheme.Dark => BuildDark(ReadAccent()),
            AppTheme.HighContrast => BuildHighContrast(),
            _ => BuildLight(ReadAccent())
        };
    }

    private static bool WindowsUsesLightApps()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is not int value || value != 0;
        }
        catch
        {
            return true;
        }
    }

    private static void WatchWindows()
    {
        if (_watching)
        {
            return;
        }

        _watching = true;
        SystemEvents.UserPreferenceChanged += (_, e) =>
        {
            if (e.Category is UserPreferenceCategory.General or UserPreferenceCategory.Color or UserPreferenceCategory.Accessibility or UserPreferenceCategory.VisualStyle)
            {
                System.Windows.Application.Current?.Dispatcher.BeginInvoke(() =>
                {
                    var next = Resolve(_preference, SystemParameters.HighContrast, WindowsUsesLightApps());

                    // A new accent colour arrives as a colour or general change, so those always re-apply.
                    if (next != Current || next == AppTheme.HighContrast || e.Category is UserPreferenceCategory.Color or UserPreferenceCategory.General)
                    {
                        Apply(_preference);
                    }
                });
            }
        };
    }

    /// <summary>The Windows accent colour in the shades Windows 11 uses; Windows' default blue if it can't be read.</summary>
    private static Accent ReadAccent()
    {
        try
        {
            var settings = new global::Windows.UI.ViewManagement.UISettings();
            Rgb Get(global::Windows.UI.ViewManagement.UIColorType type)
            {
                var color = settings.GetColorValue(type);
                return new Rgb(color.R, color.G, color.B);
            }

            return new Accent(
                Get(global::Windows.UI.ViewManagement.UIColorType.AccentDark1),
                Get(global::Windows.UI.ViewManagement.UIColorType.AccentDark2),
                Get(global::Windows.UI.ViewManagement.UIColorType.AccentLight2),
                Get(global::Windows.UI.ViewManagement.UIColorType.AccentLight3));
        }
        catch
        {
            return new Accent(Rgb.FromHex("#005FB8"), Rgb.FromHex("#003E92"), Rgb.FromHex("#60CDFF"), Rgb.FromHex("#99EBFF"));
        }
    }

    private static WpfColor C(string hex) => (WpfColor)System.Windows.Media.ColorConverter.ConvertFromString(hex);

    private static WpfColor C(Rgb color) => WpfColor.FromRgb(color.R, color.G, color.B);

    private static Dictionary<string, WpfColor> BuildLight(Accent accent)
    {
        var card = Rgb.FromHex("#FFFFFF");
        var fill = accent.Dark1;
        return new Dictionary<string, WpfColor>
        {
            ["AppBackgroundBrush"] = MicaSupported ? Colors.Transparent : C("#F3F3F3"),
            ["PanelBackgroundBrush"] = C("#FFFFFF"),
            ["SurfaceBackgroundBrush"] = C("#FFFFFF"),
            ["SoftSurfaceBrush"] = C("#F3F3F3"),
            ["HoverSurfaceBrush"] = C("#EBEBEB"),
            ["PressedSurfaceBrush"] = C("#E3E3E3"),
            ["SubtleSurfaceBrush"] = C("#FAFAFA"),
            ["BorderSoftBrush"] = C("#EBEBEB"),
            ["BorderBrush"] = C("#E0E0E0"),
            ["BorderEmphasisBrush"] = C("#8A8A8A"),
            ["FocusBorderBrush"] = C(fill),
            ["TextPrimaryBrush"] = C("#1A1A1A"),
            ["TextSecondaryBrush"] = C("#5C5C5C"),
            ["TextMutedBrush"] = C("#6B6B6B"),
            ["TextInverseBrush"] = C(ColorMath.TextOn(fill)),
            ["AccentBrush"] = C(fill),
            ["AccentHoverBrush"] = C(ColorMath.Mix(fill, card, 0.1)),
            ["AccentPressedBrush"] = C(ColorMath.Mix(fill, card, 0.2)),
            ["InfoBrush"] = C(accent.Dark2),
            ["SuccessBrush"] = C("#0F7B0F"),
            ["WarningBrush"] = C("#9D5D00"),
            ["DangerBrush"] = C("#C42B1C"),
            ["RecordingBrush"] = C("#D13438"),
            ["RecordingHoverBrush"] = C("#B92B2F"),
            ["RecordingPressedBrush"] = C("#A12428"),
            ["OnRecordingTextBrush"] = C("#FFFFFF"),
            ["ScrollThumbBrush"] = C("#A0A0A0"),
            ["ScrollThumbHoverBrush"] = C("#8A8A8A"),
            ["ScrollThumbPressedBrush"] = C("#707070"),
            ["SuccessSurfaceBrush"] = C("#DFF6DD"),
            ["OverlayButtonBrush"] = C("#E6FFFFFF"),
            ["CanvasBackgroundBrush"] = C("#EBEBEB"),
            ["CanvasInnerBrush"] = C("#F9F9F9"),
            ["NoticeBackgroundBrush"] = C("#FFF4CE"),
            ["NoticeBorderBrush"] = C("#F0D78C"),
            ["SelectedToolBrush"] = C(ColorMath.Mix(fill, card, 0.86)),
            ["ControlFillBrush"] = C("#FBFBFB"),
            ["ControlFillHoverBrush"] = C("#F6F6F6"),
            ["ControlFillPressedBrush"] = C("#F0F0F0"),
            ["ControlStrokeBrush"] = C("#E5E5E5"),
            ["ControlStrokeSecondaryBrush"] = C("#CCCCCC"),
            ["FlyoutBackgroundBrush"] = C("#F9F9F9"),
            ["FlyoutBorderBrush"] = C("#DDDDDD"),
            ["InputActiveBrush"] = C("#FFFFFF"),
            ["ControlSolidFillBrush"] = C("#FFFFFF")
        };
    }

    private static Dictionary<string, WpfColor> BuildDark(Accent accent)
    {
        var card = Rgb.FromHex("#2B2B2B");
        var fill = accent.Light2;
        return new Dictionary<string, WpfColor>
        {
            ["AppBackgroundBrush"] = MicaSupported ? Colors.Transparent : C("#202020"),
            ["PanelBackgroundBrush"] = C("#2B2B2B"),
            ["SurfaceBackgroundBrush"] = C("#2B2B2B"),
            ["SoftSurfaceBrush"] = C("#333333"),
            ["HoverSurfaceBrush"] = C("#3A3A3A"),
            ["PressedSurfaceBrush"] = C("#303030"),
            ["SubtleSurfaceBrush"] = C("#272727"),
            ["BorderSoftBrush"] = C("#363636"),
            ["BorderBrush"] = C("#404040"),
            ["BorderEmphasisBrush"] = C("#9A9A9A"),
            ["FocusBorderBrush"] = C(fill),
            ["TextPrimaryBrush"] = C("#FFFFFF"),
            ["TextSecondaryBrush"] = C("#CFCFCF"),
            ["TextMutedBrush"] = C("#A3A3A3"),
            ["TextInverseBrush"] = C(ColorMath.TextOn(fill)),
            ["AccentBrush"] = C(fill),
            ["AccentHoverBrush"] = C(ColorMath.Mix(fill, card, 0.1)),
            ["AccentPressedBrush"] = C(ColorMath.Mix(fill, card, 0.2)),
            ["InfoBrush"] = C(accent.Light3),
            ["SuccessBrush"] = C("#6CCB5F"),
            ["WarningBrush"] = C("#FCE100"),
            ["DangerBrush"] = C("#FF99A4"),
            ["RecordingBrush"] = C("#D13438"),
            ["RecordingHoverBrush"] = C("#E04B4F"),
            ["RecordingPressedBrush"] = C("#B92B2F"),
            ["OnRecordingTextBrush"] = C("#FFFFFF"),
            ["ScrollThumbBrush"] = C("#6E6E6E"),
            ["ScrollThumbHoverBrush"] = C("#8A8A8A"),
            ["ScrollThumbPressedBrush"] = C("#A0A0A0"),
            ["SuccessSurfaceBrush"] = C("#393D1B"),
            ["OverlayButtonBrush"] = C("#E62B2B2B"),
            ["CanvasBackgroundBrush"] = C("#1C1C1C"),
            ["CanvasInnerBrush"] = C("#141414"),
            ["NoticeBackgroundBrush"] = C("#433519"),
            ["NoticeBorderBrush"] = C("#6B5318"),
            ["SelectedToolBrush"] = C(ColorMath.Mix(fill, card, 0.75)),
            ["ControlFillBrush"] = C("#373737"),
            ["ControlFillHoverBrush"] = C("#3D3D3D"),
            ["ControlFillPressedBrush"] = C("#323232"),
            ["ControlStrokeBrush"] = C("#454545"),
            ["ControlStrokeSecondaryBrush"] = C("#3A3A3A"),
            ["FlyoutBackgroundBrush"] = C("#2C2C2C"),
            ["FlyoutBorderBrush"] = C("#454545"),
            ["InputActiveBrush"] = C("#1E1E1E"),
            ["ControlSolidFillBrush"] = C("#454545")
        };
    }

    /// <summary>High contrast uses the colours of the Windows contrast theme the user chose.</summary>
    private static Dictionary<string, WpfColor> BuildHighContrast()
    {
        var window = System.Windows.SystemColors.WindowColor;
        var text = System.Windows.SystemColors.WindowTextColor;
        var highlight = System.Windows.SystemColors.HighlightColor;
        var highlightText = System.Windows.SystemColors.HighlightTextColor;
        var gray = System.Windows.SystemColors.GrayTextColor;
        var hot = System.Windows.SystemColors.HotTrackColor;
        var palette = new Dictionary<string, WpfColor>();
        foreach (var key in BuildLight(new Accent(default, default, default, default)).Keys)
        {
            palette[key] = key switch
            {
                "TextPrimaryBrush" or "TextSecondaryBrush" or "InfoBrush" or "SuccessBrush" or "WarningBrush" or "DangerBrush" => text,
                "TextMutedBrush" => gray,
                "TextInverseBrush" or "OnRecordingTextBrush" => highlightText,
                "AccentBrush" or "AccentHoverBrush" or "AccentPressedBrush" or "RecordingBrush" or "RecordingHoverBrush" or "RecordingPressedBrush" or "SelectedToolBrush" => highlight,
                "FocusBorderBrush" => hot,
                "BorderSoftBrush" or "BorderBrush" or "BorderEmphasisBrush" or "NoticeBorderBrush" or "ScrollThumbBrush" or "ScrollThumbHoverBrush" or "ScrollThumbPressedBrush"
                    or "ControlStrokeBrush" or "ControlStrokeSecondaryBrush" or "FlyoutBorderBrush" => text,
                _ => window
            };
        }

        return palette;
    }

    /// <summary>A border brush that is <paramref name="edge"/> along the bottom <paramref name="depth"/> pixels and <paramref name="main"/> elsewhere.</summary>
    private static System.Windows.Media.Brush BottomEdgeBrush(WpfColor main, WpfColor edge, double depth, double edgeShare)
    {
        var brush = new LinearGradientBrush
        {
            MappingMode = BrushMappingMode.Absolute,
            StartPoint = new System.Windows.Point(0, 0),
            EndPoint = new System.Windows.Point(0, depth),
            RelativeTransform = new ScaleTransform(1, -1, 0, 0.5)
        };
        brush.GradientStops.Add(new GradientStop(edge, edgeShare));
        brush.GradientStops.Add(new GradientStop(main, 1.0));
        brush.Freeze();
        return brush;
    }

    private readonly record struct Accent(Rgb Dark1, Rgb Dark2, Rgb Light2, Rgb Light3);

    [StructLayout(LayoutKind.Sequential)]
    private struct Margins
    {
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;

        public Margins(int all)
        {
            Left = Right = Top = Bottom = all;
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("dwmapi.dll")]
    private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref Margins margins);
}
