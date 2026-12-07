namespace OpenSteps.Core.Services;

[Flags]
public enum GuideExportFormat
{
    Markdown = 1,
    Html = 2,

    /// <summary>One .html file with the screenshots and videos inside it, written next to any export folder.</summary>
    SingleHtml = 4
}
