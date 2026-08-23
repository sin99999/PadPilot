using System.Runtime.InteropServices;
using PadPilot.Core;

namespace PadPilot.Input;

public sealed class KeySender : IInputSender
{
    private const uint InputMouse = 0;
    private const uint InputKeyboard = 1;
    private const uint MouseeventfMove = 0x0001;
    private const uint MouseeventfLeftDown = 0x0002;
    private const uint MouseeventfLeftUp = 0x0004;
    private const uint MouseeventfRightDown = 0x0008;
    private const uint MouseeventfRightUp = 0x0010;
    private const uint MouseeventfMiddleDown = 0x0020;
    private const uint MouseeventfMiddleUp = 0x0040;
    private const uint MouseeventfWheel = 0x0800;
    private const uint KeyeventfExtendedKey = 0x0001;
    private const uint KeyeventfKeyup = 0x0002;
    private const uint KeyeventfScancode = 0x0008;
    private const uint MapvkVkToVsc = 0;

    public void KeyDown(ushort virtualKey) => SendKey(virtualKey, keyUp: false);

    public void KeyUp(ushort virtualKey) => SendKey(virtualKey, keyUp: true);

    public void MouseButtonDown(MouseButtonKind button) => SendMouse(DownFlag(button));

    public void MouseButtonUp(MouseButtonKind button) => SendMouse(UpFlag(button));

    public void MouseMove(int dx, int dy) => SendMouse(MouseeventfMove, dx, dy);

    public void MouseWheel(int delta) => SendMouse(MouseeventfWheel, data: unchecked((uint)delta));

    private static uint DownFlag(MouseButtonKind button)
        => button switch
        {
            MouseButtonKind.Right => MouseeventfRightDown,
            MouseButtonKind.Middle => MouseeventfMiddleDown,
            _ => MouseeventfLeftDown
        };

    private static uint UpFlag(MouseButtonKind button)
        => button switch
        {
            MouseButtonKind.Right => MouseeventfRightUp,
            MouseButtonKind.Middle => MouseeventfMiddleUp,
            _ => MouseeventfLeftUp
        };

    private static void SendMouse(uint flags, int dx = 0, int dy = 0, uint data = 0)
    {
        var input = new INPUT
        {
            type = InputMouse,
            U = new InputUnion
            {
                mi = new MOUSEINPUT
                {
                    dx = dx,
                    dy = dy,
                    mouseData = data,
                    dwFlags = flags,
                    time = 0,
                    dwExtraInfo = nint.Zero
                }
            }
        };
        SendInput(1, [input], Marshal.SizeOf<INPUT>());
    }

    private static void SendKey(ushort virtualKey, bool keyUp)
    {
        ushort scan = (ushort)MapVirtualKey(virtualKey, MapvkVkToVsc);
        uint flags = KeyeventfScancode;
        if (IsExtended(virtualKey))
        {
            flags |= KeyeventfExtendedKey;
        }

        if (keyUp)
        {
            flags |= KeyeventfKeyup;
        }

        var input = new INPUT
        {
            type = InputKeyboard,
            U = new InputUnion
            {
                ki = new KEYBDINPUT
                {
                    wVk = 0,
                    wScan = scan,
                    dwFlags = flags,
                    time = 0,
                    dwExtraInfo = nint.Zero
                }
            }
        };

        SendInput(1, [input], Marshal.SizeOf<INPUT>());
    }

    private static bool IsExtended(ushort virtualKey)
        => virtualKey is 0x21 or 0x22 or 0x23 or 0x24
            or 0x25 or 0x26 or 0x27 or 0x28
            or 0x2D or 0x2E
            or 0x5B or 0x5C or 0x5D
            or 0x6F or 0x90
            or 0xA3 or 0xA5;

    [DllImport("user32.dll")]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    private static extern uint MapVirtualKey(uint uCode, uint uMapType);

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public nint dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public nint dwExtraInfo;
    }
}
