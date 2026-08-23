using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class PressedDiffTests
{
    [Fact]
    public void NewPress_IsReported()
    {
        var previous = new HashSet<PadButton>();
        var current = new HashSet<PadButton> { PadButton.A };
        var pressed = new List<PadButton>();
        var released = new List<PadButton>();
        PressedDiff.Compute(previous, current, pressed, released);
        Assert.Equal(new[] { PadButton.A }, pressed);
        Assert.Empty(released);
    }

    [Fact]
    public void Release_IsReported()
    {
        var previous = new HashSet<PadButton> { PadButton.A, PadButton.B };
        var current = new HashSet<PadButton> { PadButton.B };
        var pressed = new List<PadButton>();
        var released = new List<PadButton>();
        PressedDiff.Compute(previous, current, pressed, released);
        Assert.Empty(pressed);
        Assert.Equal(new[] { PadButton.A }, released);
    }
}
