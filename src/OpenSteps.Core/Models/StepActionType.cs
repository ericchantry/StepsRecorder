namespace OpenSteps.Core.Models;

public enum StepActionType
{
    Click = 0,
    TextEntry = 1,
    Shortcut = 2,
    SpecialKey = 3,
    Manual = 4,
    RightClick = 5,
    DoubleClick = 6,
    Scroll = 7,

    /// <summary>Nothing happened for a while: the reader should wait before the next step.</summary>
    Wait = 8
}
