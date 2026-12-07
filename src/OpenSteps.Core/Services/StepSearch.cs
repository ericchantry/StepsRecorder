using OpenSteps.Core.Models;

namespace OpenSteps.Core.Services;

public enum StepTextField
{
    Title,
    Description
}

/// <summary>One place a search was found: in a step's title or description, at a character position.</summary>
public sealed record StepMatch(RecordedStep Step, StepTextField Field, int Start, int Length);

/// <summary>Find and replace across the step titles and descriptions of a guide.</summary>
public static class StepSearch
{
    /// <summary>Every match, in guide order: each step's title first, then its description.</summary>
    public static IReadOnlyList<StepMatch> Find(IEnumerable<RecordedStep> steps, string query, bool matchCase)
    {
        var matches = new List<StepMatch>();
        if (string.IsNullOrEmpty(query))
        {
            return matches;
        }

        foreach (var step in steps)
        {
            foreach (var field in new[] { StepTextField.Title, StepTextField.Description })
            {
                var text = TextOf(step, field);
                for (var at = IndexOf(text, query, 0, matchCase); at >= 0; at = IndexOf(text, query, at + query.Length, matchCase))
                {
                    matches.Add(new StepMatch(step, field, at, query.Length));
                }
            }
        }

        return matches;
    }

    /// <summary>The text as the editor shows it in that box.</summary>
    public static string TextOf(RecordedStep step, StepTextField field)
    {
        return (field == StepTextField.Title ? step.UserTitle : step.UserDescription) ?? string.Empty;
    }

    /// <summary>Whether the text at a match is still what was searched for (it may have been edited since).</summary>
    public static bool IsStillThere(StepMatch match, string query, bool matchCase)
    {
        var text = TextOf(match.Step, match.Field);
        return !string.IsNullOrEmpty(query)
            && match.Start + match.Length <= text.Length
            && string.Equals(text.Substring(match.Start, match.Length), query, matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Replaces one match, if the text there is still what was searched for. Returns whether it did.</summary>
    public static bool Replace(StepMatch match, string query, string replacement, bool matchCase)
    {
        if (!IsStillThere(match, query, matchCase))
        {
            return false;
        }

        var text = TextOf(match.Step, match.Field);
        SetText(match.Step, match.Field, text.Remove(match.Start, match.Length).Insert(match.Start, replacement));
        return true;
    }

    /// <summary>Replaces every match in every step. Returns how many were replaced.</summary>
    public static int ReplaceAll(IEnumerable<RecordedStep> steps, string query, string replacement, bool matchCase)
    {
        var count = 0;
        foreach (var match in Find(steps, query, matchCase).Reverse())
        {
            // From the end of each text, so earlier positions stay right.
            if (Replace(match, query, replacement, matchCase))
            {
                count++;
            }
        }

        return count;
    }

    private static void SetText(RecordedStep step, StepTextField field, string text)
    {
        if (field == StepTextField.Title)
        {
            step.UserTitle = text;
        }
        else
        {
            step.UserDescription = text;
        }
    }

    private static int IndexOf(string text, string query, int start, bool matchCase)
    {
        return start > text.Length ? -1 : text.IndexOf(query, start, matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);
    }
}
