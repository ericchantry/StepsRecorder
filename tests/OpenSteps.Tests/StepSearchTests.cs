using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class StepSearchTests
{
    private static List<RecordedStep> Guide() =>
    [
        new() { UserTitle = "Open the Portal", UserDescription = "Sign in to the portal with your portal account." },
        new() { UserTitle = "Click \"Save\"", UserDescription = null },
        new() { UserTitle = "Close the portal" }
    ];

    [Fact]
    public void FindsEveryMatchInGuideOrder()
    {
        var steps = Guide();
        var matches = StepSearch.Find(steps, "portal", matchCase: false);

        Assert.Equal(4, matches.Count);
        Assert.Equal((steps[0], StepTextField.Title, 9), (matches[0].Step, matches[0].Field, matches[0].Start));
        Assert.Equal((steps[0], StepTextField.Description, 15), (matches[1].Step, matches[1].Field, matches[1].Start));
        Assert.Equal(steps[2], matches[3].Step);
    }

    [Fact]
    public void MatchCaseFindsOnlyTheSameCase()
    {
        Assert.Single(StepSearch.Find(Guide(), "Portal", matchCase: true));
        Assert.Empty(StepSearch.Find(Guide(), "", matchCase: false));
        Assert.Empty(StepSearch.Find(Guide(), "missing", matchCase: false));
    }

    [Fact]
    public void ReplaceAllChangesEveryMatchAndKeepsTheRest()
    {
        var steps = Guide();

        var count = StepSearch.ReplaceAll(steps, "portal", "Customer Hub", matchCase: false);

        Assert.Equal(4, count);
        Assert.Equal("Open the Customer Hub", steps[0].UserTitle);
        Assert.Equal("Sign in to the Customer Hub with your Customer Hub account.", steps[0].UserDescription);
        Assert.Equal("Click \"Save\"", steps[1].UserTitle);
        Assert.Null(steps[1].UserDescription);
        Assert.Equal("Close the Customer Hub", steps[2].UserTitle);
    }

    [Fact]
    public void ReplaceOneChangesOnlyThatMatchAndOnlyIfItIsStillThere()
    {
        var steps = Guide();
        var match = StepSearch.Find(steps, "portal", matchCase: false)[1];

        Assert.True(StepSearch.Replace(match, "portal", "site", matchCase: false));
        Assert.Equal("Sign in to the site with your portal account.", steps[0].UserDescription);
        Assert.False(StepSearch.Replace(match, "portal", "site", matchCase: false));
    }

    [Fact]
    public void ReplacingWithTextThatContainsTheSearchDoesNotLoop()
    {
        var steps = new List<RecordedStep> { new() { UserTitle = "a a" } };

        Assert.Equal(2, StepSearch.ReplaceAll(steps, "a", "aa", matchCase: true));
        Assert.Equal("aa aa", steps[0].UserTitle);
    }
}
