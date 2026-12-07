using OpenSteps.Core.Models;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;

namespace OpenSteps.Core.Services;

public sealed class MarkdownExporter
{
    private readonly MarkdownBuilder _markdownBuilder;

    public MarkdownExporter(MarkdownBuilder? markdownBuilder = null)
    {
        _markdownBuilder = markdownBuilder ?? new MarkdownBuilder();
    }

    public string GetUniqueExportFolder(string parentFolder, string sessionTitle)
    {
        var safeName = ToSafeFolderName(sessionTitle);
        var candidate = Path.Combine(parentFolder, safeName);
        if (!Directory.Exists(candidate))
        {
            return candidate;
        }

        for (var i = 1; i < 1000; i++)
        {
            candidate = Path.Combine(parentFolder, $"{safeName} ({i})");
            if (!Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        return Path.Combine(parentFolder, $"{safeName} ({DateTimeOffset.Now:yyyyMMdd-HHmmss})");
    }

    public string ToSafeFolderName(string title)
    {
        var safe = string.Join(string.Empty, (title ?? string.Empty).Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '-' : ch)).Trim();
        safe = string.Join(" ", safe.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (safe.Length > 80)
        {
            safe = safe[..80].Trim();
        }

        return string.IsNullOrWhiteSpace(safe) ? "OpenSteps Guide" : safe;
    }

    public async Task<ExportResult> ExportAsync(RecordingSession session, string parentFolder, CancellationToken cancellationToken = default)
    {
        return await ExportAsync(session, parentFolder, GuideExportFormat.Markdown, cancellationToken);
    }

    public Task<ExportResult> ExportAsync(RecordingSession session, string parentFolder, GuideExportFormat formats, CancellationToken cancellationToken = default)
    {
        return ExportAsync(session, parentFolder, formats, GuideExportOptions.Default, cancellationToken);
    }

    public async Task<ExportResult> ExportAsync(RecordingSession session, string parentFolder, GuideExportFormat formats, GuideExportOptions options, CancellationToken cancellationToken = default)
    {
        var warnings = new List<string>();
        var screenshots = CollectScreenshots(session, warnings);
        var videos = options.IncludeVideo ? CollectVideos(session, warnings) : new Dictionary<int, string>();
        var outputPaths = new List<string>();

        var singleHtmlPath = string.Empty;
        if (formats.HasFlag(GuideExportFormat.SingleHtml))
        {
            singleHtmlPath = GetUniqueSingleHtmlPath(parentFolder, session.Title);
            await Task.Run(() =>
            {
                using var writer = new StreamWriter(singleHtmlPath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                WriteHtml(writer, session, options, screenshots, videos, embed: true);
            }, cancellationToken);
            outputPaths.Add(singleHtmlPath);
        }

        var exportFolder = string.Empty;
        var markdownPath = string.Empty;
        var htmlPath = string.Empty;
        var zipPath = string.Empty;
        if (formats.HasFlag(GuideExportFormat.Markdown) || formats.HasFlag(GuideExportFormat.Html))
        {
            exportFolder = GetUniqueExportFolder(parentFolder, session.Title);
            Directory.CreateDirectory(exportFolder);
            var imageDirectory = Path.Combine(exportFolder, "images");
            Directory.CreateDirectory(imageDirectory);
            foreach (var (number, screenshot) in screenshots)
            {
                cancellationToken.ThrowIfCancellationRequested();
                File.Copy(screenshot, Path.Combine(imageDirectory, $"step-{number:000}.png"), overwrite: false);
            }

            var videoLinks = new Dictionary<int, string>();
            foreach (var (number, video) in videos)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var videoDirectory = Path.Combine(exportFolder, "videos");
                Directory.CreateDirectory(videoDirectory);
                var fileName = $"recording-{number}.mp4";
                File.Copy(video, Path.Combine(videoDirectory, fileName), overwrite: false);
                videoLinks[number] = $"videos/{fileName}";
            }

            if (formats.HasFlag(GuideExportFormat.Markdown))
            {
                var markdown = _markdownBuilder.BuildMarkdown(session, options, videoLinks);
                markdownPath = Path.Combine(exportFolder, "guide.md");
                await File.WriteAllTextAsync(markdownPath, markdown, cancellationToken);
                outputPaths.Add(markdownPath);
            }

            if (formats.HasFlag(GuideExportFormat.Html))
            {
                htmlPath = Path.Combine(exportFolder, "guide.html");
                using var writer = new StringWriter();
                WriteHtml(writer, session, options, screenshots, videos, embed: false);
                await File.WriteAllTextAsync(htmlPath, writer.ToString(), cancellationToken);
                outputPaths.Add(htmlPath);
            }

            if (options.CreateZip)
            {
                zipPath = GetUniqueZipPath(exportFolder);
                await Task.Run(() => ZipFile.CreateFromDirectory(exportFolder, zipPath, CompressionLevel.Optimal, includeBaseDirectory: true), cancellationToken);
                outputPaths.Add(zipPath);
            }
        }

        return new ExportResult
        {
            ExportFolder = string.IsNullOrEmpty(exportFolder) ? parentFolder : exportFolder,
            MarkdownPath = markdownPath,
            HtmlPath = htmlPath,
            SingleHtmlPath = singleHtmlPath,
            ZipPath = zipPath,
            OutputPaths = outputPaths,
            Warnings = warnings
        };
    }

    /// <summary>
    /// Bytes of the screenshots and of the videos an export would carry, before a single-file export encodes them.
    /// Missing files are left out, as the export leaves them out.
    /// </summary>
    public static (long Screenshots, long Videos) MeasureMedia(RecordingSession session)
    {
        var ignored = new List<string>();
        return (
            CollectScreenshots(session, ignored).Values.Sum(path => new FileInfo(path).Length),
            CollectVideos(session, ignored).Values.Sum(path => new FileInfo(path).Length));
    }

    /// <summary>Step number to screenshot file, for the steps whose screenshot exists; a warning for each one missing.</summary>
    private static Dictionary<int, string> CollectScreenshots(RecordingSession session, List<string> warnings)
    {
        var screenshots = new Dictionary<int, string>();
        for (var i = 0; i < session.Steps.Count; i++)
        {
            var screenshotPath = GetExportScreenshotPath(session.Steps[i]);
            if (string.IsNullOrWhiteSpace(screenshotPath))
            {
                continue;
            }

            if (!File.Exists(screenshotPath))
            {
                warnings.Add($"Step {i + 1} screenshot was missing and was skipped.");
                continue;
            }

            screenshots[i + 1] = screenshotPath;
        }

        return screenshots;
    }

    /// <summary>Recording number to video file, for the recordings whose video exists; a warning for each one missing.</summary>
    private static Dictionary<int, string> CollectVideos(RecordingSession session, List<string> warnings)
    {
        var videos = new Dictionary<int, string>();
        foreach (var segment in session.Segments.OrderBy(s => s.Number))
        {
            if (string.IsNullOrWhiteSpace(segment.VideoPath))
            {
                continue;
            }

            if (!File.Exists(segment.VideoPath))
            {
                warnings.Add($"Recording {segment.Number} video was missing and was skipped.");
                continue;
            }

            videos[segment.Number] = segment.VideoPath;
        }

        return videos;
    }

    private static string? GetExportScreenshotPath(RecordedStep step)
    {
        if (!string.IsNullOrWhiteSpace(step.EditedScreenshotPath) && File.Exists(step.EditedScreenshotPath))
        {
            return step.EditedScreenshotPath;
        }

        return step.ScreenshotPath;
    }

    private string GetUniqueSingleHtmlPath(string parentFolder, string sessionTitle)
    {
        var safeName = ToSafeFolderName(sessionTitle);
        var candidate = Path.Combine(parentFolder, safeName + ".html");
        for (var i = 1; File.Exists(candidate) && i < 1000; i++)
        {
            candidate = Path.Combine(parentFolder, $"{safeName} ({i}).html");
        }

        return candidate;
    }

    private static string GetUniqueZipPath(string exportFolder)
    {
        var candidate = exportFolder + ".zip";
        for (var i = 1; File.Exists(candidate) && i < 1000; i++)
        {
            candidate = $"{exportFolder} ({i}).zip";
        }

        return candidate;
    }

    /// <summary>
    /// Writes the HTML guide. With <paramref name="embed"/> the screenshots and videos are written into the page as
    /// data URIs, so the page is one self-contained file; otherwise it links to images/ and videos/ beside it.
    /// </summary>
    private static void WriteHtml(TextWriter html, RecordingSession session, GuideExportOptions options, IReadOnlyDictionary<int, string> screenshots, IReadOnlyDictionary<int, string> videos, bool embed)
    {
        html.WriteLine("<!doctype html>");
        html.WriteLine("<html lang=\"en\">");
        html.WriteLine("<head>");
        html.WriteLine("<meta charset=\"utf-8\">");
        html.WriteLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        html.WriteLine($"<title>{Encode(session.Title)}</title>");
        html.WriteLine("<style>");
        html.WriteLine("body{font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',sans-serif;line-height:1.55;color:#18232b;background:#f8fcfd;margin:0;padding:40px}");
        html.WriteLine("main{max-width:1100px;margin:0 auto;background:#fff;border:1px solid #d7e7ed;border-radius:14px;padding:34px}");
        html.WriteLine("h1{margin-top:0;font-size:32px} h2{margin-top:34px;border-top:1px solid #d7e7ed;padding-top:24px}");
        html.WriteLine("img{max-width:100%;border:1px solid #d7e7ed;border-radius:10px;background:#eef7fa}");
        html.WriteLine("p{white-space:pre-wrap}");
        html.WriteLine("table{border-collapse:collapse;width:100%;font-size:14px} th,td{text-align:left;padding:6px 10px;border-bottom:1px solid #e6eef2;vertical-align:top}");
        html.WriteLine(".env th{width:180px;color:#5a6573;font-weight:600}");
        html.WriteLine(".seek{display:inline-block;font-size:13px;padding:2px 10px;border:1px solid #c9d8e0;border-radius:999px;color:#1a2233;text-decoration:none;background:#f3f8fa;cursor:pointer}");
        html.WriteLine(".seek:hover{background:#e3eef3}");
        html.WriteLine("code{background:#f1f5f8;border-radius:4px;padding:1px 5px}");
        html.WriteLine(".rec{display:grid;grid-template-columns:minmax(0,3fr) minmax(280px,2fr);gap:18px;align-items:start;margin-bottom:24px}");
        html.WriteLine("@media (max-width:860px){.rec{grid-template-columns:1fr} body{padding:12px} main{padding:18px}}");
        html.WriteLine("video{width:100%;background:#000;border-radius:10px}");
        html.WriteLine(".timeline{max-height:520px;overflow:auto;border:1px solid #e6eef2;border-radius:10px}");
        html.WriteLine(".timeline tr[data-t]{cursor:pointer} .timeline tr[data-t]:hover{background:#f3f8fa}");
        html.WriteLine(".timeline tr.current{background:#fff4d6} .timeline .time{font-family:Consolas,monospace;color:#8a93a1;white-space:nowrap}");
        html.WriteLine(".timeline .detail{display:block;color:#8a93a1;font-size:12px} .timeline tr.step td{font-weight:600;color:#1458e6}");
        html.WriteLine(".note{color:#5a6573;font-size:13px}");
        html.WriteLine(".page{color:#5a6573;font-size:13px;overflow-wrap:anywhere} .page a{color:#1458e6}");
        html.WriteLine("</style>");
        html.WriteLine("</head>");
        html.WriteLine("<body><main>");
        html.WriteLine($"<h1>{Encode(string.IsNullOrWhiteSpace(session.Title) ? "Untitled OpenSteps Guide" : session.Title.Trim())}</h1>");
        html.WriteLine("<p>Created with OpenSteps.</p>");
        AppendHtmlRecordingSection(html, session, options, videos, embed);

        if (options.IncludeEnvironment && session.Environment is { } environment)
        {
            html.WriteLine("<h2>Environment</h2>");
            html.WriteLine("<table class=\"env\">");
            foreach (var row in environment.ToRows())
            {
                html.WriteLine($"<tr><th>{Encode(row.Key)}</th><td>{Encode(row.Value)}</td></tr>");
            }

            html.WriteLine("</table>");
        }

        for (var i = 0; i < session.Steps.Count; i++)
        {
            var step = session.Steps[i];
            var number = i + 1;
            var title = string.IsNullOrWhiteSpace(step.DisplayTitle) ? $"Step {number}" : step.DisplayTitle;
            html.WriteLine($"<h2>Step {number}: {Encode(title)}</h2>");
            if (step.PageAddress is { } address)
            {
                html.WriteLine($"<p class=\"page\">Page: <a href=\"{Encode(address)}\" target=\"_blank\" rel=\"noopener noreferrer\">{Encode(address)}</a></p>");
            }
            if (step is { VideoSegment: { } segment, VideoOffsetSeconds: { } offset } && videos.ContainsKey(segment))
            {
                html.WriteLine($"<p><a class=\"seek\" href=\"#video-{segment}\" {SeekAttributes(segment, offset)}>&#9654; Watch at {TimeFormat.Format(offset)}</a></p>");
            }

            if (screenshots.TryGetValue(number, out var screenshot))
            {
                html.Write("<p><img src=\"");
                WriteSource(html, embed, screenshot, $"images/step-{number:000}.png", ImageMimeType(screenshot));
                html.WriteLine($"\" alt=\"Step {number}\"></p>");
            }

            if (MarkdownBuilder.GetFullTypedText(step) is { } typed)
            {
                html.WriteLine($"<p>Text typed: <code>{Encode(typed)}</code></p>");
            }

            if (!string.IsNullOrWhiteSpace(step.UserDescription))
            {
                html.WriteLine($"<p>{Encode(step.UserDescription.Trim())}</p>");
            }
        }

        html.WriteLine("</main>");
        if (videos.Count > 0)
        {
            html.WriteLine("<script>");
            html.WriteLine(SeekScript);
            html.WriteLine("</script>");
        }

        html.WriteLine("</body></html>");
    }

    private static void AppendHtmlRecordingSection(TextWriter html, RecordingSession session, GuideExportOptions options, IReadOnlyDictionary<int, string> videos, bool embed)
    {
        var entries = options.IncludeInputLog
            ? InputTimelineBuilder.BuildWithSteps(session.InputEvents, session.Steps)
            : [];
        var segments = session.Segments.Select(s => s.Number)
            .Concat(entries.Select(e => e.Segment))
            .Distinct()
            .Order()
            .ToList();
        if (segments.Count == 0 || (entries.Count == 0 && videos.Count == 0))
        {
            return;
        }

        html.WriteLine("<h2>Recording</h2>");
        var note = videos.Count > 0 ? "Click any row to jump to that moment in the video. " : string.Empty;
        if (session.Segments.Count > 0 && !session.Segments.Any(s => s.TypedTextCaptured))
        {
            note += "Typed characters were not recorded for this session.";
        }
        else if (entries.Count > 0)
        {
            note += "Password and other sensitive fields are masked.";
        }

        html.WriteLine($"<p class=\"note\">{Encode(note.Trim())}</p>");
        foreach (var number in segments)
        {
            var segment = session.Segments.FirstOrDefault(s => s.Number == number);
            if (segments.Count > 1)
            {
                var duration = segment is null ? string.Empty : $" ({TimeFormat.Format(segment.DurationSeconds)})";
                html.WriteLine($"<h3>Recording {number}{duration}</h3>");
            }

            var rows = entries.Where(e => e.Segment == number).ToList();
            html.WriteLine("<div class=\"rec\">");
            html.WriteLine("<div>");
            if (videos.TryGetValue(number, out var video))
            {
                html.Write($"<video id=\"video-{number}\" data-seg=\"{number}\" src=\"");
                WriteSource(html, embed, video, $"videos/recording-{number}.mp4", "video/mp4");
                html.WriteLine("\" controls preload=\"metadata\"></video>");
            }
            else
            {
                html.WriteLine("<p class=\"note\">No video for this recording.</p>");
            }

            html.WriteLine("</div>");
            html.WriteLine($"<div class=\"timeline\" id=\"timeline-{number}\"><table>");
            foreach (var entry in rows)
            {
                var css = entry.IsStep ? " class=\"step\"" : string.Empty;
                var raw = entry.RawKeys is null ? string.Empty : $"<span class=\"detail\">Keys: {Encode(entry.RawKeys)}</span>";
                var detail = entry.Detail is null ? string.Empty : $"<span class=\"detail\">{Encode(entry.Detail)}</span>";
                html.WriteLine($"<tr{css} {SeekAttributes(number, entry.OffsetSeconds)}><td class=\"time\">{entry.TimeLabel}</td><td>{Encode(entry.Label)}{raw}{detail}</td></tr>");
            }

            html.WriteLine("</table></div>");
            html.WriteLine("</div>");
        }
    }

    /// <summary>
    /// Writes a media src: the file's path in the export folder, or for a single-file export the file itself as a
    /// data URI. The file is read and encoded in chunks, so a long video is never held in memory whole, and the
    /// page needs no script to show it.
    /// </summary>
    private static void WriteSource(TextWriter html, bool embed, string sourcePath, string folderPath, string mimeType)
    {
        if (!embed)
        {
            html.Write(Encode(folderPath));
            return;
        }

        html.Write($"data:{mimeType};base64,");
        using var stream = File.OpenRead(sourcePath);
        var buffer = new byte[3 * 64 * 1024]; // A multiple of 3, so the encoded chunks join without padding between them.
        int read;
        while ((read = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false)) > 0)
        {
            html.Write(Convert.ToBase64String(buffer, 0, read));
        }
    }

    private static string ImageMimeType(string path)
    {
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            _ => "image/png"
        };
    }

    private static string SeekAttributes(int segment, double offset)
    {
        return string.Create(CultureInfo.InvariantCulture, $"data-seg=\"{segment}\" data-t=\"{offset:0.###}\"");
    }

    private const string SeekScript = """
        document.querySelectorAll('[data-t]').forEach(function (el) {
          el.addEventListener('click', function (e) {
            var video = document.getElementById('video-' + el.dataset.seg);
            if (!video) { return; }
            e.preventDefault();
            video.currentTime = Math.max(0, parseFloat(el.dataset.t) - 0.3);
            if (el.tagName === 'A') { video.scrollIntoView({ behavior: 'smooth', block: 'center' }); }
            video.play();
          });
        });
        document.querySelectorAll('video[data-seg]').forEach(function (video) {
          var box = document.getElementById('timeline-' + video.dataset.seg);
          if (!box) { return; }
          var rows = Array.prototype.slice.call(box.querySelectorAll('tr[data-t]'));
          video.addEventListener('timeupdate', function () {
            var current = null;
            for (var i = 0; i < rows.length; i++) {
              if (parseFloat(rows[i].dataset.t) <= video.currentTime + 0.05) { current = rows[i]; } else { break; }
            }
            rows.forEach(function (r) { r.classList.toggle('current', r === current); });
            if (current && !video.paused) { box.scrollTop = current.offsetTop - box.clientHeight / 2; }
          });
        });
        """;

    private static string Encode(string value)
    {
        return HtmlEncoder.Default.Encode(value);
    }
}
