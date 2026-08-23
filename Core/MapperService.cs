namespace PadPilot.Core;

public sealed class MapperService : IDisposable
{
    private readonly IPadReader _reader;
    private readonly IInputSender _sender;
    private readonly object _gate = new();
    private readonly HashSet<PadButton> _heldButtons = new();
    private readonly Dictionary<ushort, int> _keyRefs = new();
    private readonly Dictionary<MouseButtonKind, int> _mouseRefs = new();
    private readonly List<PadButton> _pressedScratch = new();
    private readonly List<PadButton> _releasedScratch = new();
    private MappingTable _mapping = new();
    private CancellationTokenSource? _cts;
    private Thread? _thread;
    private bool _lastConnected = true;
    private float _wheelAcc;

    public MapperService(IPadReader reader, IInputSender sender)
    {
        _reader = reader;
        _sender = sender;
    }

    public bool IsRunning { get; private set; }

    public event Action<bool>? ConnectionChanged;

    public void Start(MappingTable mapping)
    {
        Stop();
        lock (_gate)
        {
            _mapping = mapping.Clone();
            _heldButtons.Clear();
            _keyRefs.Clear();
            _mouseRefs.Clear();
            _wheelAcc = 0;
            _lastConnected = true;
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;
            _thread = new Thread(() => Loop(token))
            {
                IsBackground = true,
                Name = "PadPilot.Mapper"
            };
            IsRunning = true;
            _thread.Start();
        }
    }

    public void Stop()
    {
        Thread? thread;
        CancellationTokenSource? cts;
        lock (_gate)
        {
            cts = _cts;
            thread = _thread;
            _cts = null;
            _thread = null;
            IsRunning = false;
        }

        cts?.Cancel();
        if (thread is { IsAlive: true } && thread != Thread.CurrentThread)
        {
            thread.Join(1500);
        }

        cts?.Dispose();
        ReleaseHeld();
    }

    public void Dispose() => Stop();

    internal void ApplyMapping(MappingTable mapping)
    {
        _mapping = mapping.Clone();
        _wheelAcc = 0;
    }

    internal void ProcessFrame(bool connected, in PadSnapshot snapshot)
    {
        if (!connected)
        {
            ReleaseHeld();
            _wheelAcc = 0;
            if (_lastConnected)
            {
                _lastConnected = false;
                ConnectionChanged?.Invoke(false);
            }

            return;
        }

        if (!_lastConnected)
        {
            _lastConnected = true;
            ConnectionChanged?.Invoke(true);
        }

        bool leftMouse = _mapping.HasSpecialOnAny(SpecialAction.MouseMoveAnalog, PadGroups.LeftStickDirections);
        bool rightWheel = _mapping.HasSpecialOnAny(SpecialAction.MouseWheelAnalog, PadGroups.RightStickVertical);

        if (leftMouse)
        {
            AnalogMotion.ToMouseDelta(snapshot.ThumbLX, snapshot.ThumbLY, out int dx, out int dy);
            if (dx != 0 || dy != 0)
            {
                _sender.MouseMove(dx, dy);
            }
        }

        if (rightWheel)
        {
            _wheelAcc += AnalogMotion.ToWheelUnits(snapshot.ThumbRY);
            while (_wheelAcc >= 120)
            {
                _sender.MouseWheel(120);
                _wheelAcc -= 120;
            }

            while (_wheelAcc <= -120)
            {
                _sender.MouseWheel(-120);
                _wheelAcc += 120;
            }
        }

        HashSet<PadButton> current = PadDecoder.ToPressed(snapshot);
        if (leftMouse)
        {
            foreach (PadButton button in PadGroups.LeftStickDirections)
            {
                current.Remove(button);
            }
        }

        if (rightWheel)
        {
            foreach (PadButton button in PadGroups.RightStickVertical)
            {
                current.Remove(button);
            }
        }

        _pressedScratch.Clear();
        _releasedScratch.Clear();
        PressedDiff.Compute(_heldButtons, current, _pressedScratch, _releasedScratch);

        foreach (PadButton button in _releasedScratch)
        {
            ReleaseButton(button);
        }

        foreach (PadButton button in _pressedScratch)
        {
            PressButton(button);
        }
    }

    private void Loop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            bool connected = false;
            PadSnapshot snapshot = default;
            try
            {
                connected = _reader.TryRead(out snapshot);
            }
            catch (DllNotFoundException)
            {
                connected = false;
            }

            ProcessFrame(connected, snapshot);
            try
            {
                token.WaitHandle.WaitOne(8);
            }
            catch (ObjectDisposedException)
            {
                break;
            }
        }
    }

    private void PressButton(PadButton button)
    {
        _heldButtons.Add(button);
        if (!_mapping.TryGet(button, out BoundAction action) || action.IsEmpty)
        {
            return;
        }

        if (action.Special is { } special)
        {
            PressSpecial(special);
            return;
        }

        if (action.Chord is null)
        {
            return;
        }

        foreach (ushort virtualKey in action.Chord.VirtualKeys)
        {
            _keyRefs.TryGetValue(virtualKey, out int count);
            count++;
            _keyRefs[virtualKey] = count;
            if (count == 1)
            {
                _sender.KeyDown(virtualKey);
            }
        }
    }

    private void ReleaseButton(PadButton button)
    {
        if (!_heldButtons.Remove(button))
        {
            return;
        }

        if (!_mapping.TryGet(button, out BoundAction action) || action.IsEmpty)
        {
            return;
        }

        if (action.Special is { } special)
        {
            ReleaseSpecial(special);
            return;
        }

        if (action.Chord is null)
        {
            return;
        }

        for (int i = action.Chord.VirtualKeys.Count - 1; i >= 0; i--)
        {
            ushort virtualKey = action.Chord.VirtualKeys[i];
            if (!_keyRefs.TryGetValue(virtualKey, out int count))
            {
                continue;
            }

            count--;
            if (count <= 0)
            {
                _keyRefs.Remove(virtualKey);
                _sender.KeyUp(virtualKey);
            }
            else
            {
                _keyRefs[virtualKey] = count;
            }
        }
    }

    private void PressSpecial(SpecialAction special)
    {
        switch (special)
        {
            case SpecialAction.MouseLeft:
                AddMouse(MouseButtonKind.Left);
                break;
            case SpecialAction.MouseRight:
                AddMouse(MouseButtonKind.Right);
                break;
            case SpecialAction.MouseMiddle:
                AddMouse(MouseButtonKind.Middle);
                break;
            case SpecialAction.MouseWheelUp:
                _sender.MouseWheel(120);
                break;
            case SpecialAction.MouseWheelDown:
                _sender.MouseWheel(-120);
                break;
        }
    }

    private void ReleaseSpecial(SpecialAction special)
    {
        switch (special)
        {
            case SpecialAction.MouseLeft:
                ReleaseMouse(MouseButtonKind.Left);
                break;
            case SpecialAction.MouseRight:
                ReleaseMouse(MouseButtonKind.Right);
                break;
            case SpecialAction.MouseMiddle:
                ReleaseMouse(MouseButtonKind.Middle);
                break;
        }
    }

    private void AddMouse(MouseButtonKind button)
    {
        _mouseRefs.TryGetValue(button, out int count);
        count++;
        _mouseRefs[button] = count;
        if (count == 1)
        {
            _sender.MouseButtonDown(button);
        }
    }

    private void ReleaseMouse(MouseButtonKind button)
    {
        if (!_mouseRefs.TryGetValue(button, out int count))
        {
            return;
        }

        count--;
        if (count <= 0)
        {
            _mouseRefs.Remove(button);
            _sender.MouseButtonUp(button);
        }
        else
        {
            _mouseRefs[button] = count;
        }
    }

    private void ReleaseHeld()
    {
        foreach (ushort virtualKey in _keyRefs.Keys.ToArray())
        {
            _sender.KeyUp(virtualKey);
        }

        foreach (MouseButtonKind button in _mouseRefs.Keys.ToArray())
        {
            _sender.MouseButtonUp(button);
        }

        _keyRefs.Clear();
        _mouseRefs.Clear();
        _heldButtons.Clear();
        _wheelAcc = 0;
    }
}
