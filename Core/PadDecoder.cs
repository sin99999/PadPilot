namespace PadPilot.Core;

public static class PadDecoder
{
    public static HashSet<PadButton> ToPressed(
        in PadSnapshot snapshot,
        short stickDeadzone = StickDigitalizer.DefaultDeadzone,
        byte triggerThreshold = TriggerDigitalizer.DefaultThreshold)
    {
        var pressed = new HashSet<PadButton>();
        if (!snapshot.Connected)
        {
            return pressed;
        }

        AddFlag(pressed, snapshot.Buttons, XInputButtons.A, PadButton.A);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.B, PadButton.B);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.X, PadButton.X);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.Y, PadButton.Y);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.LeftShoulder, PadButton.LeftShoulder);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.RightShoulder, PadButton.RightShoulder);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.Back, PadButton.View);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.Start, PadButton.Menu);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.DPadUp, PadButton.DPadUp);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.DPadDown, PadButton.DPadDown);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.DPadLeft, PadButton.DPadLeft);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.DPadRight, PadButton.DPadRight);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.LeftThumb, PadButton.LeftStickClick);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.RightThumb, PadButton.RightStickClick);
        AddFlag(pressed, snapshot.Buttons, XInputButtons.Home, PadButton.Home);

        if (TriggerDigitalizer.IsPressed(snapshot.LeftTrigger, triggerThreshold))
        {
            pressed.Add(PadButton.LeftTrigger);
        }

        if (TriggerDigitalizer.IsPressed(snapshot.RightTrigger, triggerThreshold))
        {
            pressed.Add(PadButton.RightTrigger);
        }

        StickDigitalizer.ToDirections(
            snapshot.ThumbLX,
            snapshot.ThumbLY,
            stickDeadzone,
            out bool leftUp,
            out bool leftDown,
            out bool leftLeft,
            out bool leftRight);
        AddDir(pressed, leftUp, PadButton.LeftStickUp);
        AddDir(pressed, leftDown, PadButton.LeftStickDown);
        AddDir(pressed, leftLeft, PadButton.LeftStickLeft);
        AddDir(pressed, leftRight, PadButton.LeftStickRight);

        StickDigitalizer.ToDirections(
            snapshot.ThumbRX,
            snapshot.ThumbRY,
            stickDeadzone,
            out bool rightUp,
            out bool rightDown,
            out bool rightLeft,
            out bool rightRight);
        AddDir(pressed, rightUp, PadButton.RightStickUp);
        AddDir(pressed, rightDown, PadButton.RightStickDown);
        AddDir(pressed, rightLeft, PadButton.RightStickLeft);
        AddDir(pressed, rightRight, PadButton.RightStickRight);

        return pressed;
    }

    private static void AddFlag(HashSet<PadButton> pressed, ushort buttons, ushort flag, PadButton button)
    {
        if ((buttons & flag) != 0)
        {
            pressed.Add(button);
        }
    }

    private static void AddDir(HashSet<PadButton> pressed, bool on, PadButton button)
    {
        if (on)
        {
            pressed.Add(button);
        }
    }
}
