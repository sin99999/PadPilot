using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class AnalogMotionTests
{
    [Fact]
    public void Center_DoesNotMove()
    {
        AnalogMotion.ToMouseDelta(0, 0, out int dx, out int dy);
        Assert.Equal(0, dx);
        Assert.Equal(0, dy);
        Assert.Equal(0, AnalogMotion.ToWheelUnits(0));
    }

    [Fact]
    public void RightTilt_MovesRight_AndUpTilt_MovesScreenUp()
    {
        AnalogMotion.ToMouseDelta(30000, 0, out int dx, out int dy);
        Assert.True(dx > 0);
        Assert.Equal(0, dy);

        AnalogMotion.ToMouseDelta(0, 30000, out dx, out dy);
        Assert.Equal(0, dx);
        Assert.True(dy < 0);
    }

    [Fact]
    public void StickUp_IsPositiveWheel()
    {
        Assert.True(AnalogMotion.ToWheelUnits(30000) > 0);
        Assert.True(AnalogMotion.ToWheelUnits(-30000) < 0);
    }
}
