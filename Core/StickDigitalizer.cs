namespace PadPilot.Core;

public static class StickDigitalizer
{
    public const short DefaultDeadzone = 8192;

    public static void ToDirections(
        short x,
        short y,
        short deadzone,
        out bool up,
        out bool down,
        out bool left,
        out bool right)
    {
        up = down = left = right = false;
        int absX = Math.Abs((int)x);
        int absY = Math.Abs((int)y);
        if (absX < deadzone && absY < deadzone)
        {
            return;
        }

        if (absX >= absY)
        {
            if (x < 0)
            {
                left = true;
            }
            else
            {
                right = true;
            }
        }
        else if (y > 0)
        {
            up = true;
        }
        else
        {
            down = true;
        }
    }
}
