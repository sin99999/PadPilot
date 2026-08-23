using PadPilot.Core;

namespace PadPilot.Tests;

internal sealed class SilentSender : IInputSender
{
    public void KeyDown(ushort virtualKey)
    {
    }

    public void KeyUp(ushort virtualKey)
    {
    }

    public void MouseButtonDown(MouseButtonKind button)
    {
    }

    public void MouseButtonUp(MouseButtonKind button)
    {
    }

    public void MouseMove(int dx, int dy)
    {
    }

    public void MouseWheel(int delta)
    {
    }
}

internal sealed class IdlePad : IPadReader
{
    public bool TryRead(out PadSnapshot snapshot)
    {
        snapshot = new PadSnapshot(true, 0, 0, 0, 0, 0, 0, 0);
        return true;
    }
}
