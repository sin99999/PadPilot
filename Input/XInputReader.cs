using System.Runtime.InteropServices;
using PadPilot.Core;

namespace PadPilot.Input;

public sealed class XInputReader : IPadReader
{
    private const int Success = 0;
    private static readonly Native.GetStateDelegate? GetState = Native.TryResolve();

    public bool TryRead(out PadSnapshot snapshot)
    {
        snapshot = default;
        if (GetState is null)
        {
            return false;
        }

        int result;
        Native.XINPUT_STATE state;
        try
        {
            result = GetState(0, out state);
        }
        catch (DllNotFoundException)
        {
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }

        if (result != Success)
        {
            return false;
        }

        snapshot = new PadSnapshot(
            Connected: true,
            Buttons: state.Gamepad.wButtons,
            LeftTrigger: state.Gamepad.bLeftTrigger,
            RightTrigger: state.Gamepad.bRightTrigger,
            ThumbLX: state.Gamepad.sThumbLX,
            ThumbLY: state.Gamepad.sThumbLY,
            ThumbRX: state.Gamepad.sThumbRX,
            ThumbRY: state.Gamepad.sThumbRY);
        return true;
    }

    private static class Native
    {
        public delegate int GetStateDelegate(int userIndex, out XINPUT_STATE state);

        public static GetStateDelegate? TryResolve()
        {
            foreach (string dll in new[] { "xinput1_4.dll", "xinput1_3.dll" })
            {
                nint library = LoadLibrary(dll);
                if (library == nint.Zero)
                {
                    continue;
                }

                nint extended = GetProcAddressOrdinal(library, 100);
                if (extended != nint.Zero)
                {
                    return Marshal.GetDelegateForFunctionPointer<GetStateDelegate>(extended);
                }

                nint basic = GetProcAddressName(library, "XInputGetState");
                if (basic != nint.Zero)
                {
                    return Marshal.GetDelegateForFunctionPointer<GetStateDelegate>(basic);
                }
            }

            return null;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern nint LoadLibrary(string lpFileName);

        [DllImport("kernel32.dll", EntryPoint = "GetProcAddress", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
        private static extern nint GetProcAddressName(nint hModule, string procName);

        [DllImport("kernel32.dll", EntryPoint = "GetProcAddress", ExactSpelling = true, SetLastError = true)]
        private static extern nint GetProcAddressOrdinal(nint hModule, nint procOrdinal);

        [StructLayout(LayoutKind.Sequential)]
        public struct XINPUT_STATE
        {
            public uint dwPacketNumber;
            public XINPUT_GAMEPAD Gamepad;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct XINPUT_GAMEPAD
        {
            public ushort wButtons;
            public byte bLeftTrigger;
            public byte bRightTrigger;
            public short sThumbLX;
            public short sThumbLY;
            public short sThumbRX;
            public short sThumbRY;
        }
    }
}
