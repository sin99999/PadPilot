namespace PadPilot.Core;

public sealed class KeyChord : IEquatable<KeyChord>
{
    public static readonly KeyChord Empty = new();

    public KeyChord(params ushort[] virtualKeys)
    {
        VirtualKeys = virtualKeys.Length == 0 ? Array.Empty<ushort>() : virtualKeys.ToArray();
    }

    public KeyChord(IEnumerable<ushort> virtualKeys)
    {
        VirtualKeys = virtualKeys.ToArray();
    }

    public IReadOnlyList<ushort> VirtualKeys { get; }

    public bool IsEmpty => VirtualKeys.Count == 0;

    public static bool IsModifier(ushort virtualKey)
        => virtualKey is 0x10 or 0x11 or 0x12
            or 0xA0 or 0xA1 or 0xA2 or 0xA3 or 0xA4 or 0xA5
            or 0x5B or 0x5C;

    public bool Equals(KeyChord? other)
        => other is not null && VirtualKeys.SequenceEqual(other.VirtualKeys);

    public override bool Equals(object? obj) => obj is KeyChord other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (ushort virtualKey in VirtualKeys)
        {
            hash.Add(virtualKey);
        }

        return hash.ToHashCode();
    }

    public override string ToString() => KeyDisplay.FromChord(this);
}
