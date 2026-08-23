namespace PadPilot.Core;

public enum MouseButtonKind
{
    Left,
    Right,
    Middle
}

public interface IInputSender : IKeySender
{
    void MouseButtonDown(MouseButtonKind button);
    void MouseButtonUp(MouseButtonKind button);
    void MouseMove(int dx, int dy);
    void MouseWheel(int delta);
}
