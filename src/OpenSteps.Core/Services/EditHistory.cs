using OpenSteps.Core.Models;

namespace OpenSteps.Core.Services;

/// <summary>
/// Undo and redo for the guide editor. Each entry remembers the guide as it was before a change: its title, which
/// steps it had and in what order, and each step's title, description, page address and screenshot crop. The boxes,
/// arrows and blur drawn on a screenshot are not part of it; the step editor has its own undo for those.
/// </summary>
public sealed class EditHistory
{
    /// <summary>Changes remembered; older ones are forgotten.</summary>
    public const int Limit = 100;

    private readonly List<Entry> _undo = [];
    private readonly List<Entry> _redo = [];

    public bool CanUndo => _undo.Count > 0;

    public bool CanRedo => _redo.Count > 0;

    /// <summary>What the next undo takes back, such as "delete step".</summary>
    public string? UndoLabel => _undo.Count == 0 ? null : _undo[^1].Label;

    public string? RedoLabel => _redo.Count == 0 ? null : _redo[^1].Label;

    /// <summary>Remembers the guide as it was before a change. A new change forgets what could be redone.</summary>
    public void Record(string label, Snapshot before)
    {
        _undo.Add(new Entry(label, before));
        if (_undo.Count > Limit)
        {
            _undo.RemoveAt(0);
        }

        _redo.Clear();
    }

    /// <summary>The guide as it was before the last change, or null; <paramref name="current"/> becomes the redo.</summary>
    public Snapshot? Undo(Snapshot current)
    {
        return Move(_undo, _redo, current);
    }

    /// <summary>The guide as it was before the last undo, or null; <paramref name="current"/> becomes the undo.</summary>
    public Snapshot? Redo(Snapshot current)
    {
        return Move(_redo, _undo, current);
    }

    public void Clear()
    {
        _undo.Clear();
        _redo.Clear();
    }

    private static Snapshot? Move(List<Entry> from, List<Entry> to, Snapshot current)
    {
        if (from.Count == 0)
        {
            return null;
        }

        var entry = from[^1];
        from.RemoveAt(from.Count - 1);
        to.Add(entry with { Before = current });
        return entry.Before;
    }

    private sealed record Entry(string Label, Snapshot Before);

    public sealed record StepText(RecordedStep Step, string? Title, string? Description, string? PageAddress, ScreenBounds? Crop);

    public sealed record Snapshot(string? GuideTitle, IReadOnlyList<StepText> Steps)
    {
        public static Snapshot Of(string? guideTitle, IEnumerable<RecordedStep> steps)
        {
            return new Snapshot(guideTitle, steps.Select(step => new StepText(step, step.UserTitle, step.UserDescription, step.PageAddress, step.ScreenshotCrop)).ToList());
        }

        /// <summary>Whether nothing undo looks after differs between the two.</summary>
        public bool IsSameAs(Snapshot other)
        {
            return GuideTitle == other.GuideTitle && Steps.SequenceEqual(other.Steps);
        }

        /// <summary>
        /// Puts the steps back in <paramref name="steps"/> as they were, unticked, and returns the guide title. A step
        /// whose crop differs is handed to <paramref name="restoreCrop"/>, which redraws its screenshot with that crop.
        /// </summary>
        public string? RestoreInto(IList<RecordedStep> steps, Action<RecordedStep, ScreenBounds?>? restoreCrop = null)
        {
            steps.Clear();
            foreach (var text in Steps)
            {
                text.Step.UserTitle = text.Title;
                text.Step.UserDescription = text.Description;
                text.Step.PageAddress = text.PageAddress;
                text.Step.IsSelected = false;
                if (text.Step.ScreenshotCrop != text.Crop)
                {
                    if (restoreCrop is null)
                    {
                        text.Step.ScreenshotCrop = text.Crop;
                    }
                    else
                    {
                        restoreCrop(text.Step, text.Crop);
                    }
                }

                steps.Add(text.Step);
            }

            StepEditorOperations.RecalculateIndexes(steps);
            return GuideTitle;
        }
    }
}
