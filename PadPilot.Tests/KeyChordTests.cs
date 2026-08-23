using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class KeyChordTests
{
    [Fact]
    public void ParseAndDisplay_AltTab()
    {
        Assert.True(KeyDisplay.TryParseChord("Alt+Tab", out KeyChord chord));
        Assert.Equal(new ushort[] { 0xA4, 0x09 }, chord.VirtualKeys);
        Assert.Equal("Alt+Tab", KeyDisplay.FromChord(chord));
    }

    [Fact]
    public void Parse_LegacySingleKey_StillWorks()
    {
        Assert.True(KeyDisplay.TryParseChord("Left Ctrl", out KeyChord chord));
        Assert.Equal(new ushort[] { 0xA2 }, chord.VirtualKeys);
        Assert.Equal("Ctrl", KeyDisplay.FromChord(chord));
    }

    [Fact]
    public void Parse_Escape()
    {
        Assert.True(KeyDisplay.TryParseChord("Escape", out KeyChord chord));
        Assert.Equal(new ushort[] { 0x1B }, chord.VirtualKeys);
    }
}
