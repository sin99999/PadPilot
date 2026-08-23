using System.Runtime.InteropServices;

namespace PadPilot.Input;

internal sealed class ListenKeyboardHook : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WmKeyDown = 0x0100;
    private const int WmKeyUp = 0x0101;
    private const int WmSysKeyDown = 0x0104;
    private const int WmSysKeyUp = 0x0105;

    private readonly LowLevelProc _proc;
    private nint _hook;

    public ListenKeyboardHook()
    {
        _proc = HookCallback;
    }

    public event Action<ushort>? KeyDown;

    public event Action<ushort>? KeyUp;

    public bool Start()
    {
        if (_hook != nint.Zero)
        {
            return true;
        }

        _hook = SetWindowsHookEx(WhKeyboardLl, _proc, GetModuleHandle(null), 0);
        return _hook != nint.Zero;
    }

    public void Dispose()
    {
        if (_hook == nint.Zero)
        {
            return;
        }

        UnhookWindowsHookEx(_hook);
        _hook = nint.Zero;
    }

    private nint HookCallback(int nCode, nint wParam, nint lParam)
    {
        if (nCode >= 0)
        {
            var info = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
            ushort virtualKey = (ushort)info.vkCode;
            int message = (int)wParam;
            if (message is WmKeyDown or WmSysKeyDown)
            {
                KeyDown?.Invoke(virtualKey);
                return 1;
            }

            if (message is WmKeyUp or WmSysKeyUp)
            {
                KeyUp?.Invoke(virtualKey);
                return 1;
            }
        }

        return CallNextHookEx(_hook, nCode, wParam, lParam);
    }

    private delegate nint LowLevelProc(int nCode, nint wParam, nint lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct KBDLLHOOKSTRUCT
    {
        public uint vkCode;
        public uint scanCode;
        public uint flags;
        public uint time;
        public nuint dwExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern nint SetWindowsHookEx(int idHook, LowLevelProc lpfn, nint hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(nint hhk);

    [DllImport("user32.dll")]
    private static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern nint GetModuleHandle(string? lpModuleName);
}
