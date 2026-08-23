namespace PadPilot.Core;

public interface IKeySender
{
    void KeyDown(ushort virtualKey);
    void KeyUp(ushort virtualKey);
}
