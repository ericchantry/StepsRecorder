using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class ScreenTextPickerTests
{
    private static ScreenTextWord Word(string text, double x, double y = 100, double width = -1, double height = 20)
    {
        return new ScreenTextWord(text, x, y, width < 0 ? text.Length * 10 : width, height);
    }

    [Fact]
    public void Pick_ReturnsTheLabelUnderThePointer()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("Case", 100), Word("Search", 148)];

        Assert.Equal("Case Search", ScreenTextPicker.Pick([line], 120, 110));
    }

    [Fact]
    public void Pick_SplitsToolbarLineIntoSeparateLabels()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("File", 10), Word("Edit", 90), Word("View", 170)];

        Assert.Equal("Edit", ScreenTextPicker.Pick([line], 105, 110));
    }

    [Fact]
    public void Pick_AcceptsClickInButtonPaddingBesideTheText()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("Save", 100)];

        Assert.Equal("Save", ScreenTextPicker.Pick([line], 160, 125));
    }

    [Fact]
    public void Pick_IgnoresTextTooFarFromThePointer()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("Save", 100)];

        Assert.Null(ScreenTextPicker.Pick([line], 260, 110));
        Assert.Null(ScreenTextPicker.Pick([line], 120, 160));
    }

    [Fact]
    public void Pick_ChoosesTheNearestLine()
    {
        IReadOnlyList<ScreenTextWord> top = [Word("Name", 100, y: 100)];
        IReadOnlyList<ScreenTextWord> bottom = [Word("Address", 100, y: 126)];

        Assert.Equal("Address", ScreenTextPicker.Pick([top, bottom], 120, 134));
    }

    [Fact]
    public void Pick_IgnoresSymbolsReadFromIcons()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("@=", 100), Word("|", 125)];

        Assert.Null(ScreenTextPicker.Pick([line], 110, 110));
    }

    [Fact]
    public void Pick_LeavesOutWordsCutOffAtTheEdgeOfTheArea()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("sor", 0), Word("Governor", 38), Word("Requirements", 126)];

        var whole = ScreenTextPicker.LeaveOutCutWords(line, imageWidth: 600).ToList();

        Assert.Equal("Governor Requirements", ScreenTextPicker.Pick([whole], 150, 110));
    }

    [Fact]
    public void Pick_PrefersTheLongerOfTwoReadingsOfTheSamePlace()
    {
        IReadOnlyList<ScreenTextWord> tight = [Word("Governor", 38), Word("Cut-in", 126)];
        IReadOnlyList<ScreenTextWord> wide = [Word("Compressor", 0, width: 30), Word("Governor", 38), Word("Cut-in", 126)];

        Assert.Equal("Compressor Governor Cut-in", ScreenTextPicker.Pick([tight, wide], 150, 110));
    }

    [Fact]
    public void Pick_DropsSymbolsAroundTheLabel()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("☆Offenses", 100), Word("›", 196)];

        Assert.Equal("Offenses", ScreenTextPicker.Pick([line], 130, 110));
    }

    [Fact]
    public void Pick_RemovesShortcutHint()
    {
        IReadOnlyList<ScreenTextWord> line = [Word("Save", 100), Word("(Ctrl+S)", 148)];

        Assert.Equal("Save", ScreenTextPicker.Pick([line], 110, 110));
    }
}
