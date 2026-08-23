using System.IO;
using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class MappingStoreTests
{
    [Fact]
    public void SaveAndLoad_RoundTrip()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
        var store = new MappingStore(path);
        var table = new MappingTable();
        table.Set(PadButton.A, 0x20);
        table.Set(PadButton.B, new KeyChord(0xA4, 0x09));
        store.Save(table);

        MappingTable loaded = store.Load();
        Assert.True(loaded.TryGet(PadButton.A, out KeyChord a));
        Assert.Equal(new ushort[] { 0x20 }, a.VirtualKeys);
        Assert.True(loaded.TryGet(PadButton.B, out KeyChord b));
        Assert.Equal(new ushort[] { 0xA4, 0x09 }, b.VirtualKeys);
    }

    [Fact]
    public void SaveAndLoad_SpecialAction()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
        var store = new MappingStore(path);
        var table = new MappingTable();
        table.Set(PadButton.RightStickUp, BoundAction.FromSpecial(SpecialAction.MouseWheelAnalog));
        store.Save(table);

        MappingTable loaded = store.Load();
        Assert.True(loaded.TryGet(PadButton.RightStickUp, out BoundAction action));
        Assert.Equal(SpecialAction.MouseWheelAnalog, action.Special);
    }

    [Fact]
    public void MissingFile_ReturnsEmpty()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "missing.json");
        var store = new MappingStore(path);
        Assert.Empty(store.Load().Items);
    }
}
