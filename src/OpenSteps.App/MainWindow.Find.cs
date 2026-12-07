using OpenSteps.Core.Services;

namespace OpenSteps.App;

/// <summary>Find and replace across step titles and descriptions, from the guide editor. Replacing can be undone.</summary>
public partial class MainWindow
{
    internal async Task<bool> ReplaceFromEditorAsync(StepMatch match, string query, string replacement, bool matchCase)
    {
        if (!Steps.Contains(match.Step) || !StepSearch.IsStillThere(match, query, matchCase))
        {
            return false;
        }

        RecordEdit("replace");
        StepSearch.Replace(match, query, replacement, matchCase);
        RefreshStepViews();
        await SaveSessionAsync(showMessage: false, refreshStepViews: false);
        return true;
    }

    internal async Task<int> ReplaceAllFromEditorAsync(string query, string replacement, bool matchCase)
    {
        if (StepSearch.Find(Steps, query, matchCase).Count == 0)
        {
            return 0;
        }

        RecordEdit("replace all");
        var count = StepSearch.ReplaceAll(Steps, query, replacement, matchCase);
        RefreshStepViews();
        await SaveSessionAsync(showMessage: false, refreshStepViews: false);
        return count;
    }
}
