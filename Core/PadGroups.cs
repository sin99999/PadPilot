namespace PadPilot.Core;

public static class PadGroups
{
    public static readonly PadButton[] LeftStickDirections =
    [
        PadButton.LeftStickUp,
        PadButton.LeftStickDown,
        PadButton.LeftStickLeft,
        PadButton.LeftStickRight
    ];

    public static readonly PadButton[] RightStickVertical =
    [
        PadButton.RightStickUp,
        PadButton.RightStickDown
    ];

    public static IReadOnlyList<PadButton> RelatedFor(SpecialAction action, PadButton clicked)
    {
        if (action == SpecialAction.MouseMoveAnalog && LeftStickDirections.Contains(clicked))
        {
            return LeftStickDirections;
        }

        if (action == SpecialAction.MouseWheelAnalog && RightStickVertical.Contains(clicked))
        {
            return RightStickVertical;
        }

        return [clicked];
    }

    public static IReadOnlyList<PadButton> RelatedClear(BoundAction action, PadButton clicked)
    {
        if (action.Special is { } special)
        {
            return RelatedFor(special, clicked);
        }

        return [clicked];
    }
}
