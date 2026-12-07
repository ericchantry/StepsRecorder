using System.Diagnostics;
using System.Windows.Automation;
using OpenSteps.Core.Services;

namespace OpenSteps.Capture;

/// <summary>
/// Reads the address of the page shown in a web browser (Edge, Chrome, Firefox and other Chromium browsers) from its
/// address bar, with UI Automation. For a click, the address is read as the button goes down, before a link has
/// taken the browser somewhere else.
/// </summary>
public sealed class BrowserAddressReader
{
    /// <summary>Presses remembered at once; older reads are thrown away.</summary>
    private const int RememberedPresses = 4;

    private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(1500);

    /// <summary>The address bar: "OmniboxViewViews" in Chromium browsers, "urlbar-input" in Firefox.</summary>
    private static readonly Condition AddressBar = new OrCondition(
        new PropertyCondition(AutomationElement.ClassNameProperty, "OmniboxViewViews"),
        new PropertyCondition(AutomationElement.AutomationIdProperty, "urlbar-input"));

    /// <summary>The page itself, whose value is its full address, in Chromium browsers that share it.</summary>
    private static readonly Condition Page = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Document);

    private readonly object _sync = new();
    private readonly List<(int X, int Y, Task<string?> Read)> _presses = [];

    /// <summary>Starts reading the address of the browser window under a button press. Call from the mouse hook.</summary>
    public void Remember(int x, int y)
    {
        var read = Task.Run(() =>
        {
            var hit = NativeMethods.WindowFromPoint(new NativeMethods.POINT { X = x, Y = y });
            var root = hit == IntPtr.Zero ? IntPtr.Zero : NativeMethods.GetAncestor(hit, NativeMethods.GA_ROOT);
            return Read(root == IntPtr.Zero ? hit : root);
        });
        lock (_sync)
        {
            _presses.Add((x, y, read));
            while (_presses.Count > RememberedPresses)
            {
                _presses.RemoveAt(0);
            }
        }
    }

    /// <summary>The page address at a click: read when the button went down, or from <paramref name="window"/> now.</summary>
    public Task<string?> AddressAtClickAsync(int x, int y, IntPtr window)
    {
        Task<string?>? remembered = null;
        lock (_sync)
        {
            var index = _presses.FindLastIndex(press => press.X == x && press.Y == y);
            if (index >= 0)
            {
                remembered = _presses[index].Read;
                _presses.RemoveAt(index);
            }
        }

        return WithTimeoutAsync(remembered ?? Task.Run(() => Read(window)));
    }

    /// <summary>The address of the page shown in a browser window now; null for other windows.</summary>
    public Task<string?> AddressAsync(IntPtr window)
    {
        return WithTimeoutAsync(Task.Run(() => Read(window)));
    }

    private static async Task<string?> WithTimeoutAsync(Task<string?> reading)
    {
        try
        {
            var finished = await Task.WhenAny(reading, Task.Delay(Timeout));
            return finished == reading ? await reading : null;
        }
        catch
        {
            return null;
        }
    }

    private static string? Read(IntPtr window)
    {
        try
        {
            var processName = window == IntPtr.Zero ? null : ProcessNameOf(window);
            if (!PageAddress.IsBrowser(processName))
            {
                return null;
            }

            var root = AutomationElement.FromHandle(window);
            var shown = ValueOf(root.FindFirst(TreeScope.Descendants, AddressBar));
            if (shown is not null && !shown.Contains("://", StringComparison.Ordinal)
                && ValueOf(root.FindFirst(TreeScope.Descendants, Page)) is { } full
                && PageAddress.IsSamePage(full, shown))
            {
                // The address bar hides "https://" or "http://"; the page itself, when the browser shares it, says which.
                shown = full;
            }

            return PageAddress.Clean(shown, processName);
        }
        catch
        {
            return null;
        }
    }

    private static string? ValueOf(AutomationElement? element)
    {
        return element?.TryGetCurrentPattern(ValuePattern.Pattern, out var pattern) == true
            ? ((ValuePattern)pattern).Current.Value
            : null;
    }

    private static string? ProcessNameOf(IntPtr window)
    {
        NativeMethods.GetWindowThreadProcessId(window, out var processId);
        try
        {
            using var process = Process.GetProcessById((int)processId);
            return process.ProcessName;
        }
        catch
        {
            return null;
        }
    }
}
