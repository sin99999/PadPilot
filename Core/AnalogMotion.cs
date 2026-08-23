namespace PadPilot.Core;

public static class AnalogMotion
{
    public const short DefaultDeadzone = StickDigitalizer.DefaultDeadzone;
    public const float MaxMousePixels = 7f;
    public const float WheelUnitsPerFullTilt = 6f;

    public static void ToMouseDelta(short x, short y, out int dx, out int dy)
    {
        Normalize(x, y, DefaultDeadzone, out float nx, out float ny);
        dx = (int)Math.Round(nx * MaxMousePixels, MidpointRounding.AwayFromZero);
        dy = (int)Math.Round(-ny * MaxMousePixels, MidpointRounding.AwayFromZero);
    }

    public static float ToWheelUnits(short y)
    {
        Normalize(0, y, DefaultDeadzone, out _, out float ny);
        return ny * WheelUnitsPerFullTilt;
    }

    internal static void Normalize(short x, short y, short deadzone, out float nx, out float ny)
    {
        nx = 0;
        ny = 0;
        float fx = x;
        float fy = y;
        float magnitude = MathF.Sqrt((fx * fx) + (fy * fy));
        if (magnitude < deadzone)
        {
            return;
        }

        float span = 32767f - deadzone;
        if (span <= 0)
        {
            return;
        }

        float t = Math.Clamp((magnitude - deadzone) / span, 0, 1);
        t *= t;
        nx = (fx / magnitude) * t;
        ny = (fy / magnitude) * t;
    }
}
