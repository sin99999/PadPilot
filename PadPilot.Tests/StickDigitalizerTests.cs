using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class StickDigitalizerTests
{
    [Fact]
    public void Center_IsIdle()
    {
        StickDigitalizer.ToDirections(0, 0, StickDigitalizer.DefaultDeadzone, out bool up, out bool down, out bool left, out bool right);
        Assert.False(up);
        Assert.False(down);
        Assert.False(left);
        Assert.False(right);
    }

    [Fact]
    public void BelowDeadzone_IsIdle()
    {
        StickDigitalizer.ToDirections(500, 500, StickDigitalizer.DefaultDeadzone, out bool up, out bool down, out bool left, out bool right);
        Assert.False(up || down || left || right);
    }

    [Fact]
    public void DominantX_IsHorizontalOnly()
    {
        StickDigitalizer.ToDirections(30000, 1000, StickDigitalizer.DefaultDeadzone, out bool up, out bool down, out bool left, out bool right);
        Assert.True(right);
        Assert.False(up);
        Assert.False(down);
        Assert.False(left);
    }

    [Fact]
    public void NegativeX_IsLeft()
    {
        StickDigitalizer.ToDirections(-30000, 1000, StickDigitalizer.DefaultDeadzone, out bool up, out bool down, out bool left, out bool right);
        Assert.True(left);
        Assert.False(right);
        Assert.False(up);
        Assert.False(down);
    }

    [Fact]
    public void PositiveY_IsUp()
    {
        StickDigitalizer.ToDirections(0, 30000, StickDigitalizer.DefaultDeadzone, out bool up, out bool down, out bool left, out bool right);
        Assert.True(up);
        Assert.False(down);
        Assert.False(left);
        Assert.False(right);
    }

    [Fact]
    public void NegativeY_IsDown()
    {
        StickDigitalizer.ToDirections(0, -30000, StickDigitalizer.DefaultDeadzone, out bool up, out bool down, out bool left, out bool right);
        Assert.True(down);
        Assert.False(up);
        Assert.False(left);
        Assert.False(right);
    }
}
