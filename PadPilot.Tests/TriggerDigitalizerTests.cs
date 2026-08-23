using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class TriggerDigitalizerTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(29, false)]
    [InlineData(30, true)]
    [InlineData(255, true)]
    public void Threshold(byte value, bool expected)
    {
        Assert.Equal(expected, TriggerDigitalizer.IsPressed(value));
    }
}
