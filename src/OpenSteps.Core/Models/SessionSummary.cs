namespace OpenSteps.Core.Models;

public sealed class SessionSummary
{
    public Guid Id { get; set; }

    public string Title { get; set; } = "Untitled OpenSteps Guide";

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public int StepCount { get; set; }

    public string? ThumbnailPath { get; set; }

    public List<string> Tags { get; set; } = [];

    public bool HasTags => Tags.Count > 0;

    /// <summary>"Created Dec 7, 2026 at 11:03 AM", and when it was last changed if that was later.</summary>
    public string DatesToolTip => UpdatedAt - CreatedAt < TimeSpan.FromMinutes(1)
        ? $"Created {CreatedAt:MMM d, yyyy} at {CreatedAt:h:mm tt}"
        : $"Created {CreatedAt:MMM d, yyyy} at {CreatedAt:h:mm tt}\nLast changed {UpdatedAt:MMM d, yyyy} at {UpdatedAt:h:mm tt}";
}
