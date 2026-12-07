using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class PageAddressTests
{
    [Theory]
    [InlineData("msedge", true)]
    [InlineData("chrome.exe", true)]
    [InlineData("Firefox", true)]
    [InlineData("EXCEL", false)]
    [InlineData(null, false)]
    public void KnowsTheBrowsers(string? process, bool expected)
    {
        Assert.Equal(expected, PageAddress.IsBrowser(process));
    }

    [Theory]
    [InlineData("https://github.com/ericchantry/StepsRecorder", "https://github.com/ericchantry/StepsRecorder")]
    [InlineData("github.com/ericchantry/StepsRecorder/releases", "https://github.com/ericchantry/StepsRecorder/releases")]
    [InlineData("  https://example.com/a?id=42&tab=2#notes ", "https://example.com/a?id=42&tab=2#notes")]
    [InlineData("localhost:5000/admin", "http://localhost:5000/admin")]
    [InlineData("10.0.0.12/status", "http://10.0.0.12/status")]
    [InlineData("http://intranet.local/", "http://intranet.local/")]
    public void KeepsWebAddresses(string shown, string expected)
    {
        Assert.Equal(expected, PageAddress.Clean(shown));
    }

    [Fact]
    public void EdgeHidesOnlyHttp()
    {
        Assert.Equal("http://intranet.example.com/wiki", PageAddress.Clean("intranet.example.com/wiki", "msedge"));
        Assert.Equal("https://intranet.example.com/wiki", PageAddress.Clean("intranet.example.com/wiki", "chrome"));
        Assert.Equal("https://example.com/", PageAddress.Clean("https://example.com/", "msedge"));
    }

    [Theory]
    [InlineData("https://www.example.com/a?b=1", "example.com/a?b=1", true)]
    [InlineData("http://localhost:8765/start", "localhost:8765/start", true)]
    [InlineData("https://example.com/", "example.com", true)]
    [InlineData("https://other.com/", "example.com", false)]
    public void MatchesThePageToTheAddressBar(string full, string shown, bool expected)
    {
        Assert.Equal(expected, PageAddress.IsSamePage(full, shown));
    }

    [Theory]
    [InlineData("")]
    [InlineData("how to reset my password")]
    [InlineData("settings")]
    [InlineData("edge://settings/profiles")]
    [InlineData("about:blank")]
    public void IgnoresWhatIsNotAWebAddress(string shown)
    {
        Assert.Null(PageAddress.Clean(shown));
    }

    [Fact]
    public void TakesOutSecretsButKeepsTheRest()
    {
        Assert.Equal(
            "https://login.example.com/callback?tenant=acme&lang=en",
            PageAddress.Clean("https://login.example.com/callback?code=abc123&tenant=acme&state=xyz&access_token=t0k&lang=en&X-Amz-Signature=99"));
        Assert.Equal("https://app.example.com/home", PageAddress.Clean("https://app.example.com/home#access_token=abc&expires_in=3600"));
        Assert.Equal("https://example.com/reset", PageAddress.Clean("https://example.com/reset?password=hunter2"));
    }
}
