using System.Text;

namespace OpenSteps.Core.Services;

/// <summary>
/// The address of the web page a step happened on, read from the browser's address bar. Parts that are usually
/// secret (sign-in codes, tokens, passwords, signatures) are taken out before it is kept.
/// </summary>
public static class PageAddress
{
    private const int MaxLength = 2048;

    private static readonly HashSet<string> Browsers = new(StringComparer.OrdinalIgnoreCase)
    {
        "msedge", "chrome", "firefox", "brave", "opera", "vivaldi", "chromium"
    };

    private static readonly string[] SecretNameParts =
    [
        "token", "password", "passwd", "pwd", "secret", "apikey", "api_key", "signature", "session", "jwt",
        "assertion", "samlrequest", "samlresponse", "otp", "credential"
    ];

    private static readonly HashSet<string> SecretNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "code", "key", "sig", "sid", "state", "nonce", "pass", "auth", "authorization"
    };

    /// <summary>Whether a process is a web browser whose address bar can be read.</summary>
    public static bool IsBrowser(string? processName)
    {
        if (string.IsNullOrWhiteSpace(processName))
        {
            return false;
        }

        var name = processName.Trim();
        if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^4];
        }

        return Browsers.Contains(name);
    }

    /// <summary>
    /// A web address from what the address bar shows, or null when it shows something else, such as search words
    /// being typed. A bare "github.com/x" (browsers hide "https://") gets its "https://" back.
    /// </summary>
    public static string? Clean(string? shown)
    {
        if (string.IsNullOrWhiteSpace(shown))
        {
            return null;
        }

        var text = shown.Trim();
        if (text.Any(char.IsWhiteSpace))
        {
            return null;
        }

        if (!text.Contains("://", StringComparison.Ordinal))
        {
            var host = text.Split('/', '?', '#')[0];
            if (!host.Contains('.') && !host.StartsWith("localhost", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            text = "https://" + text;
        }

        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https" or "file"))
        {
            return null;
        }

        var builder = new StringBuilder();
        builder.Append(uri.GetLeftPart(UriPartial.Path));
        var query = KeepQuery(uri.Query);
        if (query.Length > 0)
        {
            builder.Append('?').Append(query);
        }

        // "#section" is kept; "#access_token=…" and other key=value fragments are not.
        if (uri.Fragment.Length > 1 && !uri.Fragment.Contains('='))
        {
            builder.Append(uri.Fragment);
        }

        var address = builder.ToString();
        return address.Length <= MaxLength ? address : uri.GetLeftPart(UriPartial.Path);
    }

    private static string KeepQuery(string query)
    {
        if (query.Length <= 1)
        {
            return string.Empty;
        }

        var kept = query[1..]
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(pair => !IsSecret(Uri.UnescapeDataString(pair.Split('=')[0])));
        return string.Join('&', kept);
    }

    private static bool IsSecret(string name)
    {
        return SecretNames.Contains(name)
            || SecretNameParts.Any(part => name.Contains(part, StringComparison.OrdinalIgnoreCase));
    }
}
