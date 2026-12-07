namespace OpenSteps.Core.Models;

/// <summary>A phrase said while recording, as text, with the time it started.</summary>
public sealed record SpokenNote(DateTimeOffset StartedAt, string Text);
