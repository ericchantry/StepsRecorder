using OpenSteps.Core.Models;
using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class EditHistoryTests
{
    private static List<RecordedStep> Steps(params string[] titles) =>
        titles.Select((title, i) => new RecordedStep { Index = i + 1, UserTitle = title }).ToList();

    [Fact]
    public void UndoBringsBackADeletedStepAndRedoDeletesItAgain()
    {
        var steps = Steps("Open", "Save", "Close");
        var saved = steps[1];
        var history = new EditHistory();

        history.Record("delete step", EditHistory.Snapshot.Of("Guide", steps));
        steps.Remove(saved);
        Assert.Equal("delete step", history.UndoLabel);

        var title = history.Undo(EditHistory.Snapshot.Of("Guide", steps))!.RestoreInto(steps);
        Assert.Equal("Guide", title);
        Assert.Same(saved, steps[1]);
        Assert.Equal([1, 2, 3], steps.Select(step => step.Index));
        Assert.True(history.CanRedo);
        Assert.False(history.CanUndo);

        history.Redo(EditHistory.Snapshot.Of("Guide", steps))!.RestoreInto(steps);
        Assert.Equal(["Open", "Close"], steps.Select(step => step.UserTitle));
        Assert.True(history.CanUndo);
    }

    [Fact]
    public void UndoPutsTextOrderAndGuideTitleBack()
    {
        var steps = Steps("Open", "Save");
        steps[0].UserDescription = "First";
        steps[1].PageAddress = "https://example.com/";
        var history = new EditHistory();

        history.Record("typing", EditHistory.Snapshot.Of("Old title", steps));
        steps[0].UserDescription = "Changed";
        steps[1].PageAddress = null;
        (steps[0], steps[1]) = (steps[1], steps[0]);

        var title = history.Undo(EditHistory.Snapshot.Of("New title", steps))!.RestoreInto(steps);

        Assert.Equal("Old title", title);
        Assert.Equal(["Open", "Save"], steps.Select(step => step.UserTitle));
        Assert.Equal("First", steps[0].UserDescription);
        Assert.Equal("https://example.com/", steps[1].PageAddress);
    }

    [Fact]
    public void ANewChangeForgetsWhatCouldBeRedone()
    {
        var steps = Steps("Open");
        var history = new EditHistory();
        history.Record("add step", EditHistory.Snapshot.Of("Guide", steps));
        history.Undo(EditHistory.Snapshot.Of("Guide", steps));
        Assert.True(history.CanRedo);

        history.Record("move step", EditHistory.Snapshot.Of("Guide", steps));

        Assert.False(history.CanRedo);
        Assert.Null(history.Redo(EditHistory.Snapshot.Of("Guide", steps)));
    }

    [Fact]
    public void OnlyTheLastHundredChangesAreKept()
    {
        var steps = Steps("Open");
        var history = new EditHistory();
        for (var i = 0; i < EditHistory.Limit + 5; i++)
        {
            history.Record($"change {i}", EditHistory.Snapshot.Of("Guide", steps));
        }

        var undone = 0;
        while (history.Undo(EditHistory.Snapshot.Of("Guide", steps)) is not null)
        {
            undone++;
        }

        Assert.Equal(EditHistory.Limit, undone);
    }

    [Fact]
    public void SnapshotsCompareTextAndWhichSteps()
    {
        var steps = Steps("Open", "Save");
        var before = EditHistory.Snapshot.Of("Guide", steps);
        Assert.True(before.IsSameAs(EditHistory.Snapshot.Of("Guide", steps)));

        steps[0].UserTitle = "Open the app";
        Assert.False(before.IsSameAs(EditHistory.Snapshot.Of("Guide", steps)));
        Assert.False(EditHistory.Snapshot.Of("Guide", steps).IsSameAs(EditHistory.Snapshot.Of("Other", steps)));
    }

    [Fact]
    public void UndoPutsTheCropBackThroughTheRedraw()
    {
        var steps = Steps("Open");
        var history = new EditHistory();
        history.Record("crop to click", EditHistory.Snapshot.Of("Guide", steps));
        steps[0].ScreenshotCrop = new ScreenBounds(10, 10, 400, 300);

        var redrawn = new List<(RecordedStep, ScreenBounds?)>();
        history.Undo(EditHistory.Snapshot.Of("Guide", steps))!.RestoreInto(steps, (step, crop) => redrawn.Add((step, crop)));

        Assert.Equal([(steps[0], (ScreenBounds?)null)], redrawn);
        Assert.True(history.CanRedo);
    }
}
