namespace OpenSteps.Core.Services;

/// <summary>A word read from the screen, with its box in the same pixels as the click point.</summary>
public readonly record struct ScreenTextWord(string Text, double X, double Y, double Width, double Height);

/// <summary>
/// Picks the label a click landed on from text read off the screen (OCR), for apps that do not say what their
/// controls are called. A line is split where the space between two words is wider than a normal word gap, so a
/// toolbar read as "File Edit View" gives "Edit" for a click on Edit. Only text under the pointer, or just beside it
/// (the padding of a button), is used; anything further away is ignored rather than guessed.
/// </summary>
public static class ScreenTextPicker
{
    /// <summary>A space wider than this many text heights starts a new label.</summary>
    private const double LabelGap = 0.9;

    /// <summary>How far left or right of a label, in text heights, a click still counts as on it.</summary>
    private const double SideTolerance = 1.5;

    /// <summary>How far above or below a label, in text heights, a click still counts as on it.</summary>
    private const double EdgeTolerance = 0.8;

    /// <summary>Words this close to the left or right edge of the area read were probably cut in half.</summary>
    private const double EdgeMargin = 3;

    /// <summary>The words of one OCR pass that are not cut off at the left or right side of the image it read.</summary>
    public static IEnumerable<ScreenTextWord> LeaveOutCutWords(IEnumerable<ScreenTextWord> words, double imageWidth)
    {
        return words.Where(word => word.X >= EdgeMargin && word.X + word.Width <= imageWidth - EdgeMargin);
    }

    /// <summary>
    /// The label nearest the click. Lines may come from several OCR passes over the same place; when two labels are
    /// equally near, the longer one wins, so a whole row beats the part of it a tighter crop could see.
    /// </summary>
    public static string? Pick(IEnumerable<IReadOnlyList<ScreenTextWord>> lines, double clickX, double clickY)
    {
        string? best = null;
        var bestDistance = double.MaxValue;
        foreach (var line in lines)
        {
            foreach (var label in SplitIntoLabels(line))
            {
                var height = label.Max(word => word.Height);
                var left = label[0].X;
                var right = label[^1].X + label[^1].Width;
                var top = label.Min(word => word.Y);
                var bottom = label.Max(word => word.Y + word.Height);
                var dx = Math.Max(0, Math.Max(left - clickX, clickX - right));
                var dy = Math.Max(0, Math.Max(top - clickY, clickY - bottom));
                if (dx > height * SideTolerance || dy > height * EdgeTolerance)
                {
                    continue;
                }

                var distance = dx * dx + dy * dy;
                if (distance <= bestDistance && Clean(label) is { } text && (distance < bestDistance || text.Length > best!.Length))
                {
                    best = text;
                    bestDistance = distance;
                }
            }
        }

        return best;
    }

    private static IEnumerable<List<ScreenTextWord>> SplitIntoLabels(IReadOnlyList<ScreenTextWord> line)
    {
        var words = line.Where(word => !string.IsNullOrWhiteSpace(word.Text) && word.Height > 0).OrderBy(word => word.X).ToList();
        if (words.Count == 0)
        {
            yield break;
        }

        var height = words.Max(word => word.Height);
        var current = new List<ScreenTextWord> { words[0] };
        for (var i = 1; i < words.Count; i++)
        {
            var previous = words[i - 1];
            var gap = words[i].X - (previous.X + previous.Width);
            if (gap > height * LabelGap)
            {
                yield return current;
                current = [];
            }

            current.Add(words[i]);
        }

        yield return current;
    }

    /// <summary>
    /// The label as title text, or null when it is not words (stray marks, icons read as symbols). Symbols at either
    /// end, such as a favourite star or a "›" arrow read with the label, are dropped.
    /// </summary>
    private static string? Clean(IReadOnlyList<ScreenTextWord> label)
    {
        var joined = string.Join(' ', label.Select(word => word.Text.Trim()));
        var start = 0;
        var end = joined.Length;
        while (start < end && !char.IsLetterOrDigit(joined[start]) && !"(\"'#$".Contains(joined[start]))
        {
            start++;
        }

        while (end > start && !char.IsLetterOrDigit(joined[end - 1]) && !")\"'%".Contains(joined[end - 1]))
        {
            end--;
        }

        var text = StepTitleGenerator.CleanLabel(joined[start..end]);
        if (text is null)
        {
            return null;
        }

        var letters = text.Count(char.IsLetter);
        return letters >= 2 && letters + text.Count(char.IsDigit) >= text.Count(c => !char.IsWhiteSpace(c)) / 2.0 ? text : null;
    }
}
