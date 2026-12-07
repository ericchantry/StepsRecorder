using System.ComponentModel;
using OpenSteps.Core.Services;

namespace OpenSteps.App;

/// <summary>
/// Undo and redo in the guide editor (Ctrl+Z, Ctrl+Y): deleting, merging, moving, duplicating and adding steps, and
/// changes to the guide title and to step titles, descriptions and page addresses. Recording more steps starts afresh.
/// </summary>
public partial class MainWindow
{
    private readonly EditHistory _history = new();
    private EditHistory.Snapshot? _textEditStart;

    public bool CanUndo => _history.CanUndo;

    public bool CanRedo => _history.CanRedo;

    public string UndoToolTip => _history.UndoLabel is { } label ? $"Undo {label} (Ctrl+Z)" : "Undo (Ctrl+Z)";

    public string RedoToolTip => _history.RedoLabel is { } label ? $"Redo {label} (Ctrl+Y)" : "Redo (Ctrl+Y)";

    private EditHistory.Snapshot TakeSnapshot()
    {
        return EditHistory.Snapshot.Of(_session.Title, Steps);
    }

    /// <summary>Call just before a change to the step list, so it can be undone.</summary>
    private void RecordEdit(string label)
    {
        FinishTextEdit();
        _history.Record(label, TakeSnapshot());
        RaiseHistoryChanged();
    }

    /// <summary>A title or description box got focus: what is typed in it until it loses focus is one change.</summary>
    internal void BeginTextEditFromEditor()
    {
        _textEditStart ??= TakeSnapshot();
    }

    internal void EndTextEditFromEditor()
    {
        FinishTextEdit();
    }

    private void FinishTextEdit()
    {
        if (_textEditStart is not { } start)
        {
            return;
        }

        _textEditStart = null;
        if (!start.IsSameAs(TakeSnapshot()))
        {
            _history.Record(start.GuideTitle != _session.Title ? "rename guide" : "typing", start);
            RaiseHistoryChanged();
        }
    }

    internal Task UndoFromEditorAsync()
    {
        FinishTextEdit();
        return RestoreAsync(_history.Undo(TakeSnapshot()));
    }

    internal Task RedoFromEditorAsync()
    {
        FinishTextEdit();
        return RestoreAsync(_history.Redo(TakeSnapshot()));
    }

    private async Task RestoreAsync(EditHistory.Snapshot? snapshot)
    {
        if (snapshot is null)
        {
            return;
        }

        var title = snapshot.RestoreInto(Steps, RestoreCrop) ?? string.Empty;
        _session.Title = title;
        SetEditorTitle(title);
        SyncSessionOrder();
        RaiseHistoryChanged();
        await SaveSessionAsync(showMessage: false);
    }

    /// <summary>Forgets every change, when another guide is opened or more steps are recorded.</summary>
    private void ClearEditHistory()
    {
        _history.Clear();
        _textEditStart = null;
        RaiseHistoryChanged();
    }

    private void RaiseHistoryChanged()
    {
        foreach (var name in new[] { nameof(CanUndo), nameof(CanRedo), nameof(UndoToolTip), nameof(RedoToolTip) })
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
