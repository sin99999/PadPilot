using System.IO;
using System.Windows.Input;
using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class MainViewModelTests
{
    [Fact]
    public void AssignAndClear_UpdatesFieldAndFile()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
        var store = new MappingStore(path);
        var mapper = new MapperService(new IdlePad(), new SilentSender());
        var vm = new MainViewModel(mapper, store, action => action());

        vm.BeginListen(PadButton.A);
        Assert.Equal("…", vm.GetFieldText(PadButton.A));
        vm.ApplyListenKey(Key.Space);
        Assert.Equal("Space", vm.GetFieldText(PadButton.A));

        vm.BeginListen(PadButton.A);
        vm.ApplyListenKey(Key.Escape);
        Assert.Equal("Escape", vm.GetFieldText(PadButton.A));

        vm.ClearAssignment(PadButton.A);
        Assert.Equal("—", vm.GetFieldText(PadButton.A));

        MappingTable loaded = new MappingStore(path).Load();
        Assert.False(loaded.TryGet(PadButton.A, out BoundAction _));
    }

    [Fact]
    public void ComboAndLoneModifier_Assign()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
        var vm = new MainViewModel(
            new MapperService(new IdlePad(), new SilentSender()),
            new MappingStore(path),
            action => action());

        vm.BeginListen(PadButton.A);
        vm.HandleListenKeyDown(0xA4);
        Assert.Equal("Alt+…", vm.GetFieldText(PadButton.A));
        vm.HandleListenKeyDown(0x09);
        Assert.Equal("Alt+Tab", vm.GetFieldText(PadButton.A));

        vm.BeginListen(PadButton.B);
        vm.HandleListenKeyDown(0xA4);
        vm.HandleListenKeyUp(0xA4);
        Assert.Equal("Alt", vm.GetFieldText(PadButton.B));
    }

    [Fact]
    public void SpecialPicker_AssignsAnalogToWholeLeftStick()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
        var vm = new MainViewModel(
            new MapperService(new IdlePad(), new SilentSender()),
            new MappingStore(path),
            action => action());

        vm.BeginListen(PadButton.LeftStickUp);
        Assert.True(vm.ShowSpecialPanel);
        vm.AssignSpecial(SpecialAction.MouseMoveAnalog);
        Assert.Equal("カーソル", vm.GetFieldText(PadButton.LeftStickUp));
        Assert.Equal("カーソル", vm.GetFieldText(PadButton.LeftStickRight));
        Assert.False(vm.ShowSpecialPanel);

        MappingTable loaded = new MappingStore(path).Load();
        Assert.True(loaded.TryGet(PadButton.LeftStickDown, out BoundAction action));
        Assert.Equal(SpecialAction.MouseMoveAnalog, action.Special);
    }

    [Fact]
    public void Start_LocksEditing()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
        var mapper = new MapperService(new IdlePad(), new SilentSender());
        var vm = new MainViewModel(mapper, new MappingStore(path), action => action());
        vm.StartCommand.Execute(null);
        Assert.True(vm.IsRunning);
        Assert.False(vm.CanEdit);
        Assert.Equal(MainViewModel.StatusRunning, vm.StatusText);
        vm.StopCommand.Execute(null);
        Assert.False(vm.IsRunning);
        Assert.Equal(MainViewModel.StatusStopped, vm.StatusText);
    }

    [Fact]
    public void SetLanguage_SwitchesStatusAndSpecialFieldText()
    {
        string mapPath = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "mapping.json");
        string langPath = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "settings.json");
        var languages = new LanguageStore(langPath);
        var vm = new MainViewModel(
            new MapperService(new IdlePad(), new SilentSender()),
            new MappingStore(mapPath),
            action => action(),
            languages);

        vm.BeginListen(PadButton.LeftStickUp);
        vm.AssignSpecial(SpecialAction.MouseMoveAnalog);
        Assert.Equal("カーソル", vm.GetFieldText(PadButton.LeftStickUp));
        Assert.Equal(MainViewModel.StatusStopped, vm.StatusText);

        vm.SetLanguage(UiLanguage.English);
        Assert.Equal("Cursor", vm.GetFieldText(PadButton.LeftStickUp));
        Assert.Equal(UiStrings.English.StatusStopped, vm.StatusText);
        Assert.Equal(UiLanguage.English, new LanguageStore(langPath).Load());
    }
}
