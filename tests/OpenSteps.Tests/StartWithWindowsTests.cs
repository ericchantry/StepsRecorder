using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class StartWithWindowsTests
{
    private const string Exe = @"C:\Users\pat\AppData\Local\Programs\OpenSteps\OpenSteps.App.exe";

    [Fact]
    public void TheRunValueQuotesThePathAndSaysItIsAStartupLaunch()
    {
        Assert.Equal("\"C:\\Users\\pat\\AppData\\Local\\Programs\\OpenSteps\\OpenSteps.App.exe\" --startup", StartWithWindows.CommandFor(Exe));
    }

    [Theory]
    [InlineData("\"C:\\Users\\pat\\AppData\\Local\\Programs\\OpenSteps\\OpenSteps.App.exe\" --startup", true)]
    [InlineData("\"c:\\users\\pat\\appdata\\local\\programs\\opensteps\\OpenSteps.App.exe\" --startup ", true)]
    [InlineData("\"D:\\Old\\OpenSteps.App.exe\" --startup", false)]
    [InlineData(null, false)]
    public void KnowsWhetherTheRunValueStartsThisCopy(string? command, bool expected)
    {
        Assert.Equal(expected, StartWithWindows.StartsThisCopy(command, Exe));
    }

    [Fact]
    public void SpotsAStartupLaunch()
    {
        Assert.True(StartWithWindows.IsStartupLaunch(["--startup"]));
        Assert.False(StartWithWindows.IsStartupLaunch([]));
    }
}
