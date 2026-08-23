namespace PadPilot.Core;

public static class TriggerDigitalizer
{
    public const byte DefaultThreshold = 30;

    public static bool IsPressed(byte value, byte threshold = DefaultThreshold)
        => value >= threshold;
}
