using System.Windows;
using OpenSteps.Core.Services;

namespace OpenSteps.App;

public partial class ExportOptionsWindow : Window
{
    private readonly long _screenshotBytes;
    private readonly long _videoBytes;

    public ExportOptionsWindow(bool hasVideo = false, bool hasInputLog = false, bool hasEnvironment = false, long screenshotBytes = 0, long videoBytes = 0)
    {
        _screenshotBytes = screenshotBytes;
        _videoBytes = videoBytes;
        InitializeComponent();
        VideoCheckBox.IsEnabled = hasVideo;
        VideoCheckBox.IsChecked = hasVideo;
        if (!hasVideo)
        {
            VideoDescription.Text = "No video was recorded for this guide.";
        }

        InputLogCheckBox.IsEnabled = hasInputLog;
        InputLogCheckBox.IsChecked = hasInputLog;
        EnvironmentCheckBox.IsEnabled = hasEnvironment;
        EnvironmentCheckBox.IsChecked = hasEnvironment;

        foreach (var box in new[] { VideoCheckBox, MarkdownCheckBox, HtmlCheckBox })
        {
            box.Checked += (_, _) => UpdateChoices();
            box.Unchecked += (_, _) => UpdateChoices();
        }

        UpdateChoices();
    }

    /// <summary>Shows how big the single file will be with the current choices, and offers the zip only when there is a folder to zip.</summary>
    private void UpdateChoices()
    {
        var size = SingleFileSize.Estimate(_screenshotBytes + (VideoCheckBox.IsChecked == true ? _videoBytes : 0));
        var tooBigToEmail = size > SingleFileSize.EmailLimitBytes;
        SingleFileSizeText.Text = tooBigToEmail
            ? $"{SingleFileSize.Describe(size)}: too big for most email. Share it from OneDrive, SharePoint or Teams."
            : $"{SingleFileSize.Describe(size)}.";
        SingleFileSizeText.SetResourceReference(ForegroundProperty, tooBigToEmail ? "WarningBrush" : "TextSecondaryBrush");

        var hasFolder = MarkdownCheckBox.IsChecked == true || HtmlCheckBox.IsChecked == true;
        ZipCheckBox.IsEnabled = hasFolder;
        if (!hasFolder)
        {
            ZipCheckBox.IsChecked = false;
        }
    }

    public GuideExportFormat SelectedFormats { get; private set; } = GuideExportFormat.SingleHtml;

    public GuideExportOptions SelectedOptions { get; private set; } = GuideExportOptions.Default;

    private void Continue_Click(object sender, RoutedEventArgs e)
    {
        var formats = 0;
        if (SingleFileCheckBox.IsChecked == true)
        {
            formats |= (int)GuideExportFormat.SingleHtml;
        }

        if (MarkdownCheckBox.IsChecked == true)
        {
            formats |= (int)GuideExportFormat.Markdown;
        }

        if (HtmlCheckBox.IsChecked == true)
        {
            formats |= (int)GuideExportFormat.Html;
        }

        if (formats == 0)
        {
            System.Windows.MessageBox.Show("Choose at least one export file type.", "OpenSteps", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        SelectedFormats = (GuideExportFormat)formats;
        SelectedOptions = new GuideExportOptions(
            IncludeVideo: VideoCheckBox.IsChecked == true,
            IncludeInputLog: InputLogCheckBox.IsChecked == true,
            IncludeEnvironment: EnvironmentCheckBox.IsChecked == true,
            CreateZip: ZipCheckBox.IsChecked == true);
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
