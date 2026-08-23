using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class MapperServiceTests
{
    [Fact]
    public void PressAndRelease_SendsMatchingKeys()
    {
        var sender = new FakeSender();
        var mapper = new MapperService(new FakePad(), sender);
        var table = new MappingTable();
        table.Set(PadButton.A, 0x20);
        mapper.ApplyMapping(table);

        mapper.ProcessFrame(true, Pressed(XInputButtons.A));
        mapper.ProcessFrame(true, Pressed(0));

        Assert.Equal(new[] { (ushort)0x20 }, sender.Downs);
        Assert.Equal(new[] { (ushort)0x20 }, sender.Ups);
    }

    [Fact]
    public void Disconnect_ReleasesHeldKeys()
    {
        var sender = new FakeSender();
        var mapper = new MapperService(new FakePad(), sender);
        var table = new MappingTable();
        table.Set(PadButton.A, 0x20);
        mapper.ApplyMapping(table);

        mapper.ProcessFrame(true, Pressed(XInputButtons.A));
        mapper.ProcessFrame(false, default);

        Assert.Equal(new[] { (ushort)0x20 }, sender.Ups);
    }

    [Fact]
    public void SharedKey_WaitsForLastRelease()
    {
        var sender = new FakeSender();
        var mapper = new MapperService(new FakePad(), sender);
        var table = new MappingTable();
        table.Set(PadButton.A, 0x20);
        table.Set(PadButton.B, 0x20);
        mapper.ApplyMapping(table);

        mapper.ProcessFrame(true, Pressed((ushort)(XInputButtons.A | XInputButtons.B)));
        mapper.ProcessFrame(true, Pressed(XInputButtons.B));

        Assert.Single(sender.Downs);
        Assert.Empty(sender.Ups);

        mapper.ProcessFrame(true, Pressed(0));
        Assert.Single(sender.Ups);
    }

    [Fact]
    public void StartThenStop_ReleasesHeldKey()
    {
        var pad = new FakePad { Current = Pressed(XInputButtons.A) };
        var sender = new FakeSender();
        using var mapper = new MapperService(pad, sender);
        var table = new MappingTable();
        table.Set(PadButton.A, 0x20);
        mapper.Start(table);
        WaitUntil(() => sender.Downs.Count > 0, TimeSpan.FromSeconds(1));
        mapper.Stop();
        Assert.Contains((ushort)0x20, sender.Downs);
        Assert.Contains((ushort)0x20, sender.Ups);
    }

    [Fact]
    public void Combo_SendsModifiersThenKey_AndReleasesReverse()
    {
        var sender = new FakeSender();
        var mapper = new MapperService(new FakePad(), sender);
        var table = new MappingTable();
        table.Set(PadButton.A, new KeyChord(0xA4, 0x09));
        mapper.ApplyMapping(table);

        mapper.ProcessFrame(true, Pressed(XInputButtons.A));
        mapper.ProcessFrame(true, Pressed(0));

        Assert.Equal(new ushort[] { 0xA4, 0x09 }, sender.Downs);
        Assert.Equal(new ushort[] { 0x09, 0xA4 }, sender.Ups);
    }

    [Fact]
    public void LeftStickAnalog_MovesMouse_AndSkipsDigitalKeys()
    {
        var sender = new FakeSender();
        var mapper = new MapperService(new FakePad(), sender);
        var table = new MappingTable();
        table.Set(PadButton.LeftStickUp, BoundAction.FromSpecial(SpecialAction.MouseMoveAnalog));
        table.Set(PadButton.LeftStickDown, BoundAction.FromSpecial(SpecialAction.MouseMoveAnalog));
        table.Set(PadButton.LeftStickLeft, BoundAction.FromSpecial(SpecialAction.MouseMoveAnalog));
        table.Set(PadButton.LeftStickRight, BoundAction.FromSpecial(SpecialAction.MouseMoveAnalog));
        table.Set(PadButton.A, 0x20);
        mapper.ApplyMapping(table);

        mapper.ProcessFrame(true, new PadSnapshot(true, 0, 0, 0, 30000, 0, 0, 0));
        Assert.NotEmpty(sender.Moves);
        Assert.True(sender.Moves[0].Dx > 0);
        Assert.Empty(sender.Downs);

        mapper.ProcessFrame(true, new PadSnapshot(true, XInputButtons.A, 0, 0, 0, 0, 0, 0));
        Assert.Equal(new[] { (ushort)0x20 }, sender.Downs);
    }

    [Fact]
    public void RightStickAnalog_SendsWheelAfterAccumulation()
    {
        var sender = new FakeSender();
        var mapper = new MapperService(new FakePad(), sender);
        var table = new MappingTable();
        table.Set(PadButton.RightStickUp, BoundAction.FromSpecial(SpecialAction.MouseWheelAnalog));
        mapper.ApplyMapping(table);

        var fullUp = new PadSnapshot(true, 0, 0, 0, 0, 0, 0, 30000);
        for (int i = 0; i < 40; i++)
        {
            mapper.ProcessFrame(true, fullUp);
        }

        Assert.Contains(120, sender.Wheels);
    }

    [Fact]
    public void MouseButtonAndDiscreteWheel()
    {
        var sender = new FakeSender();
        var mapper = new MapperService(new FakePad(), sender);
        var table = new MappingTable();
        table.Set(PadButton.A, BoundAction.FromSpecial(SpecialAction.MouseLeft));
        table.Set(PadButton.B, BoundAction.FromSpecial(SpecialAction.MouseWheelUp));
        mapper.ApplyMapping(table);

        mapper.ProcessFrame(true, Pressed(XInputButtons.A));
        mapper.ProcessFrame(true, Pressed((ushort)(XInputButtons.A | XInputButtons.B)));
        mapper.ProcessFrame(true, Pressed(0));

        Assert.Equal(new[] { MouseButtonKind.Left }, sender.MouseDowns);
        Assert.Equal(new[] { MouseButtonKind.Left }, sender.MouseUps);
        Assert.Equal(new[] { 120 }, sender.Wheels);
    }

    private static PadSnapshot Pressed(ushort buttons)
        => new(true, buttons, 0, 0, 0, 0, 0, 0);

    private static void WaitUntil(Func<bool> condition, TimeSpan timeout)
    {
        DateTime deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            if (condition())
            {
                return;
            }

            Thread.Sleep(10);
        }

        Assert.Fail("条件を待つ時間が切れました。");
    }

    private sealed class FakePad : IPadReader
    {
        public PadSnapshot Current { get; set; }

        public bool TryRead(out PadSnapshot snapshot)
        {
            snapshot = Current;
            return snapshot.Connected;
        }
    }

    private sealed class FakeSender : IInputSender
    {
        public List<ushort> Downs { get; } = new();
        public List<ushort> Ups { get; } = new();
        public List<(int Dx, int Dy)> Moves { get; } = new();
        public List<int> Wheels { get; } = new();
        public List<MouseButtonKind> MouseDowns { get; } = new();
        public List<MouseButtonKind> MouseUps { get; } = new();

        public void KeyDown(ushort virtualKey) => Downs.Add(virtualKey);

        public void KeyUp(ushort virtualKey) => Ups.Add(virtualKey);

        public void MouseButtonDown(MouseButtonKind button) => MouseDowns.Add(button);

        public void MouseButtonUp(MouseButtonKind button) => MouseUps.Add(button);

        public void MouseMove(int dx, int dy) => Moves.Add((dx, dy));

        public void MouseWheel(int delta) => Wheels.Add(delta);
    }
}
