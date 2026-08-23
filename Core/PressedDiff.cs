namespace PadPilot.Core;

public static class PressedDiff
{
    public static void Compute(
        IReadOnlySet<PadButton> previous,
        IReadOnlySet<PadButton> current,
        ICollection<PadButton> newlyPressed,
        ICollection<PadButton> newlyReleased)
    {
        foreach (PadButton button in current)
        {
            if (!previous.Contains(button))
            {
                newlyPressed.Add(button);
            }
        }

        foreach (PadButton button in previous)
        {
            if (!current.Contains(button))
            {
                newlyReleased.Add(button);
            }
        }
    }
}
