namespace OpenSteps.Core.Services;

/// <summary>
/// "Start with Windows": a value under the user's own Run key (HKCU), so no administrator rights are needed. Windows
/// starts OpenSteps with <see cref="StartupArgument"/> when the user signs in.
/// </summary>
public static class StartWithWindows
{
    public const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public const string ValueName = "OpenSteps";

    /// <summary>Tells OpenSteps it was started at sign-in, so it opens without taking the keyboard.</summary>
    public const string StartupArgument = "--startup";

    /// <summary>What goes in the Run value for this copy of OpenSteps.</summary>
    public static string CommandFor(string exePath)
    {
        return $"\"{exePath}\" {StartupArgument}";
    }

    /// <summary>Whether a Run value starts this copy of OpenSteps (and not, say, an older one somewhere else).</summary>
    public static bool StartsThisCopy(string? command, string exePath)
    {
        return command is not null && string.Equals(command.Trim(), CommandFor(exePath), StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsStartupLaunch(IEnumerable<string> args)
    {
        return args.Any(arg => string.Equals(arg, StartupArgument, StringComparison.OrdinalIgnoreCase));
    }
}
