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
    [InlineData("localhost:5000/admin", "https://localhost:5000/admin")]
    [InlineData("http://intranet.local/", "http://intranet.local/")]
    public void KeepsWebAddresses(string shown, string expected)
    {
        Assert.Equal(expected, PageAddress.Clean(shown));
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
