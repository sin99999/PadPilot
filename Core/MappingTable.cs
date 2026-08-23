namespace PadPilot.Core;

public sealed class MappingTable
{
    private readonly Dictionary<PadButton, BoundAction> _map = new();

    public MappingTable()
    {
    }

    public MappingTable(IEnumerable<KeyValuePair<PadButton, BoundAction>> pairs)
    {
        foreach (KeyValuePair<PadButton, BoundAction> pair in pairs)
        {
            _map[pair.Key] = pair.Value;
        }
    }

    public IReadOnlyDictionary<PadButton, BoundAction> Items => _map;

    public void Set(PadButton button, BoundAction action)
    {
        if (action.IsEmpty)
        {
            _map.Remove(button);
            return;
        }

        _map[button] = action;
    }

    public void Set(PadButton button, KeyChord chord) => Set(button, BoundAction.FromKeyboard(chord));

    public void Set(PadButton button, ushort virtualKey) => Set(button, new KeyChord(virtualKey));

    public void Remove(PadButton button) => _map.Remove(button);

    public bool TryGet(PadButton button, out BoundAction action)
        => _map.TryGetValue(button, out action!);

    public bool TryGet(PadButton button, out KeyChord chord)
    {
        if (_map.TryGetValue(button, out BoundAction? action) && action.Chord is { } found)
        {
            chord = found;
            return true;
        }

        chord = KeyChord.Empty;
        return false;
    }

    public bool HasSpecialOnAny(SpecialAction special, IEnumerable<PadButton> buttons)
    {
        foreach (PadButton button in buttons)
        {
            if (_map.TryGetValue(button, out BoundAction? action) && action.Special == special)
            {
                return true;
            }
        }

        return false;
    }

    public MappingTable Clone() => new(_map);
}
