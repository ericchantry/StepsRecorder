using System.Windows;
using OpenSteps.Core.Models;

namespace OpenSteps.App;

/// <summary>
/// All of OpenSteps' settings in one place: theme and text size, what is recorded, wait steps and updates. Changes
/// apply straight away and are saved; the recorder bar keeps its quick switches for the recording options.
/// </summary>
public partial class SettingsWindow : Window
{
    private readonly MainWindow _controller;
    private readonly bool _loading;

    public SettingsWindow(MainWindow controller)
    {
        _controller = controller;
        _loading = true;
        InitializeComponent();
        DataContext = controller;

        (controller.ThemePreference switch
        {
            AppThemePreference.Light => ThemeLight,
            AppThemePreference.Dark => ThemeDark,
            _ => ThemeSystem
        }).IsChecked = true;
        TextSizeList.ItemsSource = controller.GetTextSizeChoices();
        WaitStepList.ItemsSource = controller.GetWaitStepChoices();
        VersionText.Text = $"You have OpenSteps {MainWindow.CurrentVersion}.";
        _loading = false;
    }

    private void Theme_Checked(object sender, RoutedEventArgs e)
    {
        if (_loading)
        {
            return;
        }

        _controller.ThemePreference = sender == ThemeLight
            ? AppThemePreference.Light
            : sender == ThemeDark ? AppThemePreference.Dark : AppThemePreference.System;
    }

    private void TextSize_Checked(object sender, RoutedEventArgs e)
    {
        if (!_loading && sender is FrameworkElement { DataContext: TextSizeChoice choice })
        {
            _controller.SetTextScale(choice.Scale);
        }
    }

    private void WaitStep_Checked(object sender, RoutedEventArgs e)
    {
        if (!_loading && sender is FrameworkElement { DataContext: WaitStepChoice choice })
        {
            _controller.SetWaitStepSeconds(choice.Seconds);
        }
    }

    private async void CheckNow_Click(object sender, RoutedEventArgs e)
    {
        await _controller.CheckForUpdatesFromSettingsAsync();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
