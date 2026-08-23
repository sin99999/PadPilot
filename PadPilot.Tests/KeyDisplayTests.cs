using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class KeyDisplayTests
{
    [Theory]
    [InlineData((ushort)0x20, "Space")]
    [InlineData((ushort)0x0D, "Enter")]
    [InlineData((ushort)0x41, "A")]
    [InlineData((ushort)0xA2, "Left Ctrl")]
    [InlineData((ushort)0x1B, "Escape")]
    [InlineData((ushort)0x70, "F1")]
    public void FromVirtualKey_UsesFriendlyName(ushort virtualKey, string expected)
    {
        Assert.Equal(expected, KeyDisplay.FromVirtualKey(virtualKey));
    }

    [Theory]
    [InlineData("Space", (ushort)0x20)]
    [InlineData("left ctrl", (ushort)0xA2)]
    [InlineData("LeftCtrl", (ushort)0xA2)]
    [InlineData("F1", (ushort)0x70)]
    public void TryParse_AcceptsAliases(string text, ushort expected)
    {
        Assert.True(KeyDisplay.TryParse(text, out ushort virtualKey));
        Assert.Equal(expected, virtualKey);
    }
}
