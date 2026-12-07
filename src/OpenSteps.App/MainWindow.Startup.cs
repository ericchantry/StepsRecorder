using System.ComponentModel;
using Microsoft.Win32;
using OpenSteps.Core.Services;

namespace OpenSteps.App;

/// <summary>"Start with Windows": the user's own Run key starts this copy of OpenSteps at sign-in. No admin needed.</summary>
public partial class MainWindow
{
    private static string ExePath => Environment.ProcessPath ?? System.IO.Path.Combine(AppContext.BaseDirectory, "OpenSteps.App.exe");

    /// <summary>On when the Run key starts this copy. One left behind by a copy somewhere else counts as off.</summary>
    public bool StartWithWindowsEnabled
    {
        get
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(StartWithWindows.RunKeyPath);
                return StartWithWindows.StartsThisCopy(key?.GetValue(StartWithWindows.ValueName) as string, ExePath);
            }
            catch
            {
                return false;
            }
        }
        set
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(StartWithWindows.RunKeyPath);
                if (value)
                {
                    key.SetValue(StartWithWindows.ValueName, StartWithWindows.CommandFor(ExePath));
                }
                else
                {
                    key.DeleteValue(StartWithWindows.ValueName, throwOnMissingValue: false);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"OpenSteps couldn't change whether it starts with Windows:\n{ex.Message}",
                    "OpenSteps",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
            }

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StartWithWindowsEnabled)));
        }
    }
}
