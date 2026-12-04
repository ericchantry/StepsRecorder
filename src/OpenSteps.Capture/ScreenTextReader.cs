using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using OpenSteps.Core.Services;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace OpenSteps.Capture;

/// <summary>
/// Reads the label under a click with the OCR built into Windows, for apps that do not tell UI Automation what their
/// controls are called (or refuse it). Only a small area around the pointer is read, nothing is saved, and when
/// Windows has no OCR language installed or reading takes too long the result is simply null.
/// </summary>
public sealed class ScreenTextReader
{
    private const int AreaWidth = 560;
    private const int AreaHeight = 160;

    /// <summary>UI text is small; OCR reads it far more reliably at twice the size.</summary>
    private const int Scale = 2;

    private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(1000);

    private readonly Lazy<OcrEngine?> _engine = new(CreateEngine);

    /// <param name="x">Click point in physical virtual-screen pixels, as the mouse hook reports it.</param>
    /// <param name="y">Click point in physical virtual-screen pixels, as the mouse hook reports it.</param>
    public async Task<string?> ReadAtAsync(int x, int y)
    {
        try
        {
            var reading = ReadCoreAsync(x, y);
            var finished = await Task.WhenAny(reading, Task.Delay(Timeout));
            return finished == reading ? await reading : null;
        }
        catch
        {
            return null;
        }
    }

    private async Task<string?> ReadCoreAsync(int x, int y)
    {
        if (_engine.Value is not { } engine)
        {
            return null;
        }

        var area = Rectangle.Intersect(
            new Rectangle(x - AreaWidth / 2, y - AreaHeight / 2, AreaWidth, AreaHeight),
            SystemInformation.VirtualScreen);
        if (area.Width < 16 || area.Height < 16)
        {
            return null;
        }

        using var png = new MemoryStream();
        using (var captured = new Bitmap(area.Width, area.Height, PixelFormat.Format32bppArgb))
        using (var scaled = new Bitmap(area.Width * Scale, area.Height * Scale, PixelFormat.Format32bppArgb))
        {
            using (var graphics = Graphics.FromImage(captured))
            {
                graphics.CopyFromScreen(area.Left, area.Top, 0, 0, area.Size, CopyPixelOperation.SourceCopy);
            }

            using (var graphics = Graphics.FromImage(scaled))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(captured, 0, 0, scaled.Width, scaled.Height);
            }

            scaled.Save(png, ImageFormat.Png);
        }

        png.Position = 0;
        var decoder = await BitmapDecoder.CreateAsync(png.AsRandomAccessStream());
        using var image = await decoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
        var result = await engine.RecognizeAsync(image);

        var lines = result.Lines
            .Select(line => (IReadOnlyList<ScreenTextWord>)line.Words
                .Select(word => new ScreenTextWord(word.Text, word.BoundingRect.X, word.BoundingRect.Y, word.BoundingRect.Width, word.BoundingRect.Height))
                .ToList())
            .ToList();
        return ScreenTextPicker.Pick(lines, (x - area.Left) * Scale, (y - area.Top) * Scale);
    }

    private static OcrEngine? CreateEngine()
    {
        try
        {
            return OcrEngine.TryCreateFromUserProfileLanguages();
        }
        catch
        {
            return null;
        }
    }
}
