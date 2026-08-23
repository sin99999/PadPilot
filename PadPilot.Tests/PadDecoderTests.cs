using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class PadDecoderTests
{
    [Fact]
    public void Disconnected_IsEmpty()
    {
        var snapshot = new PadSnapshot(false, XInputButtons.A, 255, 255, 30000, 30000, 30000, 30000);
        Assert.Empty(PadDecoder.ToPressed(snapshot));
    }

    [Fact]
    public void FaceAndShoulders_MapToButtons()
    {
        ushort buttons = (ushort)(XInputButtons.A | XInputButtons.LeftShoulder | XInputButtons.Back);
        var snapshot = new PadSnapshot(true, buttons, 0, 0, 0, 0, 0, 0);
        HashSet<PadButton> pressed = PadDecoder.ToPressed(snapshot);
        Assert.Contains(PadButton.A, pressed);
        Assert.Contains(PadButton.LeftShoulder, pressed);
        Assert.Contains(PadButton.View, pressed);
        Assert.DoesNotContain(PadButton.B, pressed);
    }

    [Fact]
    public void TriggerAndStick_BecomeDigital()
    {
        var snapshot = new PadSnapshot(true, 0, 40, 0, 0, 30000, 0, 0);
        HashSet<PadButton> pressed = PadDecoder.ToPressed(snapshot);
        Assert.Contains(PadButton.LeftTrigger, pressed);
        Assert.Contains(PadButton.LeftStickUp, pressed);
        Assert.DoesNotContain(PadButton.RightTrigger, pressed);
    }

    [Fact]
    public void Home_MapsFromGuideBit()
    {
        var snapshot = new PadSnapshot(true, XInputButtons.Home, 0, 0, 0, 0, 0, 0);
        Assert.Contains(PadButton.Home, PadDecoder.ToPressed(snapshot));
    }
}
