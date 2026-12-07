using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class VoiceNotesTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 7, 10, 0, 0, TimeSpan.FromHours(-7));

    private static RecordedStep StepAt(double seconds) => new() { Timestamp = Start.AddSeconds(seconds) };

    private static SpokenNote Said(double seconds, string text) => new(Start.AddSeconds(seconds), text);

    [Fact]
    public void WhatIsSaidBeforeAClickGoesWithThatClick()
    {
        var first = StepAt(5);
        var second = StepAt(12);

        var given = VoiceNotes.AssignToSteps([first, second], [Said(1, "open the configure menu"), Said(8, "then click save")]);

        Assert.Equal(2, given);
        Assert.Equal("Open the configure menu.", first.UserDescription);
        Assert.Equal("Then click save.", second.UserDescription);
    }

    [Fact]
    public void WhatIsSaidAfterTheLastStepGoesWithTheLastStep()
    {
        var first = StepAt(5);
        var last = StepAt(9);

        VoiceNotes.AssignToSteps([last, first], [Said(15, "that saves the code")]);

        Assert.Null(first.UserDescription);
        Assert.Equal("That saves the code.", last.UserDescription);
    }

    [Fact]
    public void SeveralPhrasesForOneStepAreJoinedInOrder()
    {
        var step = StepAt(10);

        VoiceNotes.AssignToSteps([step], [Said(6, "pick the court"), Said(2, "open the case")]);

        Assert.Equal("Open the case. Pick the court.", step.UserDescription);
    }

    [Fact]
    public void AnExistingDescriptionIsKeptAndAddedTo()
    {
        var step = StepAt(10);
        step.UserDescription = "Typed by hand.";

        VoiceNotes.AssignToSteps([step], [Said(3, "and said aloud")]);

        Assert.Equal("Typed by hand. And said aloud.", step.UserDescription);
    }

    [Fact]
    public void NothingHappensWithoutStepsOrWords()
    {
        Assert.Equal(0, VoiceNotes.AssignToSteps([], [Said(1, "hello")]));

        var step = StepAt(1);
        Assert.Equal(0, VoiceNotes.AssignToSteps([step], [Said(0, "   ")]));
        Assert.Null(step.UserDescription);
    }

    [Theory]
    [InlineData("then click save", "Then click save.")]
    [InlineData("is that  the right court?", "Is that the right court?")]
    [InlineData("  done.", "Done.")]
    public void TidyCapitalisesAndEndsTheSentence(string said, string expected)
    {
        Assert.Equal(expected, VoiceNotes.Tidy(said));
    }

    [Fact]
    public void ItCanTurnVoiceNotesOff()
    {
        Assert.True(RecordingPolicy.FromValues(name => name == RecordingPolicy.DisableVoiceNotesValue ? 1 : null).DisableVoiceNotes);
        Assert.False(RecordingPolicy.FromValues(_ => null).DisableVoiceNotes);
    }
}
