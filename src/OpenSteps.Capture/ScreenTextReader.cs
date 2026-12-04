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
/// controls are called (or refuse it). The strip of screen around the pointer is copied the moment the button goes
/// down (<see cref="Remember"/>), before the app reacts to the click, and only read later if the step needs it.
/// Nothing is saved; when Windows has no OCR language or reading takes too long the result is simply null.
/// </summary>
public sealed class ScreenTextReader
{
    /// <summary>Wide enough to hold a whole row of a list or grid, so its text is not cut off.</summary>
    private const int AreaWidth = 1200;
    private const int AreaHeight = 160;

    /// <summary>
    /// The OCR in Windows finds text only within a range of sizes, and which labels it finds changes with the crop
    /// and the scale, so the copy is read three ways and every word found is used: a tight crop around the pointer
    /// at twice the size, then the whole strip at twice and at normal size.
    /// </summary>
    private static readonly (int Width, int Height, int Scale)[] Passes = [(400, 48, 2), (AreaWidth, AreaHeight, 2), (AreaWidth, AreaHeight, 1)];

    /// <summary>Presses remembered at once; older copies are thrown away.</summary>
    private const int RememberedPresses = 4;

    private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(1000);

    private readonly Lazy<OcrEngine?> _engine = new(CreateEngine);
    private readonly object _sync = new();
    private readonly List<(int X, int Y, Task<Snapshot?> Copy)> _presses = [];

    /// <summary>Copies the screen around a button press in the background. Call from the mouse hook.</summary>
    public void Remember(int x, int y)
    {
        var copy = Task.Run(() => Copy(x, y));
        lock (_sync)
        {
            _presses.Add((x, y, copy));
            while (_presses.Count > RememberedPresses)
            {
                Discard(_presses[0].Copy);
                _presses.RemoveAt(0);
            }
        }
    }

    /// <summary>The label at the click, read from the copy made when the button went down, or from the screen now.</summary>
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

        Task<Snapshot?>? remembered = null;
        lock (_sync)
        {
            var index = _presses.FindLastIndex(press => press.X == x && press.Y == y);
            if (index >= 0)
            {
                remembered = _presses[index].Copy;
                _presses.RemoveAt(index);
            }
        }

        using var snapshot = remembered is not null ? await remembered : Copy(x, y);
        if (snapshot is null)
        {
            return null;
        }

        var clickX = x - snapshot.Area.Left;
        var clickY = y - snapshot.Area.Top;
        var lines = new List<IReadOnlyList<ScreenTextWord>>();
        foreach (var (width, height, scale) in Passes)
        {
            var crop = Rectangle.Intersect(
                new Rectangle(clickX - width / 2, clickY - height / 2, width, height),
                new Rectangle(Point.Empty, snapshot.Image.Size));
            if (crop.Width < 16 || crop.Height < 16)
            {
                continue;
            }

            using var png = Prepare(snapshot.Image, crop, scale);
            var decoder = await BitmapDecoder.CreateAsync(png.AsRandomAccessStream());
            using var image = await decoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
            var result = await engine.RecognizeAsync(image);
            foreach (var line in result.Lines)
            {
                // Back to the copy's own pixels, so words from every pass can be compared.
                var words = line.Words
                    .Select(word => new ScreenTextWord(word.Text, word.BoundingRect.X, word.BoundingRect.Y, word.BoundingRect.Width, word.BoundingRect.Height));
                lines.Add(ScreenTextPicker.LeaveOutCutWords(words, image.PixelWidth)
                    .Select(word => word with
                    {
                        X = crop.X + word.X / scale,
                        Y = crop.Y + word.Y / scale,
                        Width = word.Width / scale,
                        Height = word.Height / scale
                    })
                    .ToList());
            }
        }

        return ScreenTextPicker.Pick(lines, clickX, clickY);
    }

    /// <summary>A copy of the screen area around the point.</summary>
    private static Snapshot? Copy(int x, int y)
    {
        try
        {
            var area = Rectangle.Intersect(
                new Rectangle(x - AreaWidth / 2, y - AreaHeight / 2, AreaWidth, AreaHeight),
                SystemInformation.VirtualScreen);
            if (area.Width < 16 || area.Height < 16)
            {
                return null;
            }

            var image = new Bitmap(area.Width, area.Height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(image))
            {
                graphics.CopyFromScreen(area.Left, area.Top, 0, 0, area.Size, CopyPixelOperation.SourceCopy);
            }

            return new Snapshot(area, image);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Part of the copy at <paramref name="scale"/> times its size, as a PNG for the OCR engine.</summary>
    private static MemoryStream Prepare(Bitmap image, Rectangle crop, int scale)
    {
        var png = new MemoryStream();
        using (var scaled = new Bitmap(crop.Width * scale, crop.Height * scale, PixelFormat.Format32bppArgb))
        {
            using (var graphics = Graphics.FromImage(scaled))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(image, new Rectangle(0, 0, scaled.Width, scaled.Height), crop, GraphicsUnit.Pixel);
            }

            scaled.Save(png, ImageFormat.Png);
        }

        png.Position = 0;
        return png;
    }

    private static void Discard(Task<Snapshot?> copy)
    {
        copy.ContinueWith(done => done.Result?.Dispose(), TaskContinuationOptions.OnlyOnRanToCompletion);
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

    private sealed record Snapshot(Rectangle Area, Bitmap Image) : IDisposable
    {
        public void Dispose()
        {
            Image.Dispose();
        }
    }
}
