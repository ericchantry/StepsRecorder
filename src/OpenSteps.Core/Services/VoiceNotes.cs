using OpenSteps.Core.Models;

namespace OpenSteps.Core.Services;

/// <summary>Turns phrases said while recording into step descriptions.</summary>
public static class VoiceNotes
{
    /// <summary>
    /// Adds each phrase to the description of the step it was said for: the first step at or after the moment the
    /// phrase started, because people say what they are about to do ("now open the Configure menu") and then do it.
    /// Phrases said after the last step go to the last step. Existing descriptions are kept and added to.
    /// </summary>
    /// <returns>How many steps were given text.</returns>
    public static int AssignToSteps(IReadOnlyList<RecordedStep> steps, IEnumerable<SpokenNote> notes)
    {
        var ordered = steps.OrderBy(step => step.Timestamp).ToList();
        if (ordered.Count == 0)
        {
            return 0;
        }

        var said = new Dictionary<RecordedStep, List<string>>();
        foreach (var note in notes.Where(note => !string.IsNullOrWhiteSpace(note.Text)).OrderBy(note => note.StartedAt))
        {
            var step = ordered.FirstOrDefault(candidate => candidate.Timestamp >= note.StartedAt) ?? ordered[^1];
            if (!said.TryGetValue(step, out var phrases))
            {
                said[step] = phrases = [];
            }

            phrases.Add(Tidy(note.Text));
        }

        foreach (var (step, phrases) in said)
        {
            var text = string.Join(" ", phrases);
            step.UserDescription = string.IsNullOrWhiteSpace(step.UserDescription) ? text : $"{step.UserDescription.TrimEnd()} {text}";
        }

        return said.Count;
    }

    /// <summary>Dictation comes back in lower case with no full stop: "then click save" becomes "Then click save."</summary>
    public static string Tidy(string text)
    {
        var trimmed = string.Join(" ", text.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (trimmed.Length == 0)
        {
            return trimmed;
        }

        trimmed = char.ToUpperInvariant(trimmed[0]) + trimmed[1..];
        return trimmed[^1] is '.' or '?' or '!' ? trimmed : trimmed + ".";
    }
}
