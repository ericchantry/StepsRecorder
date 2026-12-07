using System.Globalization;
using System.Speech.Recognition;
using OpenSteps.Core.Models;

namespace OpenSteps.Capture;

/// <summary>
/// Turns what is said into the default microphone into text while recording, with the speech recognizer built into
/// Windows. Recognition runs on this PC: nothing is sent anywhere and no audio is kept, only the recognized phrases
/// and the time each one started. Listening stops completely while paused.
/// </summary>
public sealed class VoiceNoteRecorder : IDisposable
{
    /// <summary>Phrases the recognizer is less sure of than this are mostly background noise.</summary>
    private const float MinimumConfidence = 0.4f;

    private readonly object _sync = new();
    private readonly List<SpokenNote> _notes = [];
    private SpeechRecognitionEngine? _engine;

    /// <summary>Whether Windows has a speech recognizer this PC can use.</summary>
    public static bool IsAvailable => FindRecognizer() is not null;

    /// <summary>Starts listening. Throws when there is no recognizer or no microphone.</summary>
    public void Start()
    {
        lock (_sync)
        {
            if (_engine is not null)
            {
                return;
            }

            var recognizer = FindRecognizer() ?? throw new InvalidOperationException("Windows speech recognition is not installed on this PC.");
            var engine = new SpeechRecognitionEngine(recognizer);
            try
            {
                engine.LoadGrammar(new DictationGrammar());
                engine.SetInputToDefaultAudioDevice();
                engine.SpeechRecognized += OnSpeechRecognized;
                engine.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch
            {
                engine.Dispose();
                throw;
            }

            _engine = engine;
        }
    }

    /// <summary>Stops listening and lets go of the microphone; <see cref="Start"/> carries on with the same notes.</summary>
    public void Pause()
    {
        SpeechRecognitionEngine? engine;
        lock (_sync)
        {
            engine = _engine;
            _engine = null;
        }

        if (engine is not null)
        {
            engine.SpeechRecognized -= OnSpeechRecognized;
            engine.RecognizeAsyncCancel();
            engine.Dispose();
        }
    }

    /// <summary>Stops listening, letting a phrase in progress finish, and returns everything recognized.</summary>
    public async Task<IReadOnlyList<SpokenNote>> StopAsync()
    {
        SpeechRecognitionEngine? engine;
        lock (_sync)
        {
            engine = _engine;
            _engine = null;
        }

        if (engine is not null)
        {
            var finished = new TaskCompletionSource();
            engine.RecognizeCompleted += (_, _) => finished.TrySetResult();
            engine.RecognizeAsyncStop();
            await Task.WhenAny(finished.Task, Task.Delay(TimeSpan.FromSeconds(3)));
            engine.SpeechRecognized -= OnSpeechRecognized;
            engine.Dispose();
        }

        lock (_sync)
        {
            return _notes.ToList();
        }
    }

    public void Dispose()
    {
        Pause();
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        var result = e.Result;
        if (result.Confidence < MinimumConfidence || string.IsNullOrWhiteSpace(result.Text))
        {
            return;
        }

        var startedAt = result.Audio is { } audio ? new DateTimeOffset(audio.StartTime) : DateTimeOffset.Now;
        lock (_sync)
        {
            _notes.Add(new SpokenNote(startedAt, result.Text.Trim()));
        }
    }

    /// <summary>The recognizer for the Windows display language, else the same language in another region, else US English.</summary>
    private static RecognizerInfo? FindRecognizer()
    {
        try
        {
            var installed = SpeechRecognitionEngine.InstalledRecognizers();
            var culture = CultureInfo.CurrentUICulture;
            return installed.FirstOrDefault(r => r.Culture.Name == culture.Name)
                ?? installed.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == culture.TwoLetterISOLanguageName)
                ?? installed.FirstOrDefault(r => r.Culture.Name == "en-US");
        }
        catch
        {
            return null;
        }
    }
}
