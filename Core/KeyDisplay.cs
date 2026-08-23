namespace PadPilot.Core;

public static class KeyDisplay
{
    private static readonly Dictionary<ushort, string> Names = new()
    {
        [0x08] = "Backspace",
        [0x09] = "Tab",
        [0x0D] = "Enter",
        [0x13] = "Pause",
        [0x14] = "Caps Lock",
        [0x1B] = "Escape",
        [0x20] = "Space",
        [0x21] = "Page Up",
        [0x22] = "Page Down",
        [0x23] = "End",
        [0x24] = "Home",
        [0x25] = "Left",
        [0x26] = "Up",
        [0x27] = "Right",
        [0x28] = "Down",
        [0x2C] = "Print Screen",
        [0x2D] = "Insert",
        [0x2E] = "Delete",
        [0x5B] = "Left Win",
        [0x5C] = "Right Win",
        [0x5D] = "App",
        [0x6A] = "Num *",
        [0x6B] = "Num +",
        [0x6D] = "Num -",
        [0x6E] = "Num .",
        [0x6F] = "Num /",
        [0x90] = "Num Lock",
        [0x91] = "Scroll Lock",
        [0xA0] = "Left Shift",
        [0xA1] = "Right Shift",
        [0xA2] = "Left Ctrl",
        [0xA3] = "Right Ctrl",
        [0xA4] = "Left Alt",
        [0xA5] = "Right Alt",
        [0xBA] = ";",
        [0xBB] = "=",
        [0xBC] = ",",
        [0xBD] = "-",
        [0xBE] = ".",
        [0xBF] = "/",
        [0xC0] = "`",
        [0xDB] = "[",
        [0xDC] = "\\",
        [0xDD] = "]",
        [0xDE] = "'"
    };

    private static readonly Dictionary<string, ushort> ParseMap = BuildParseMap();

    public static string FromVirtualKey(ushort virtualKey)
    {
        if (Names.TryGetValue(virtualKey, out string? name))
        {
            return name;
        }

        if (virtualKey is >= 0x30 and <= 0x39)
        {
            return ((char)virtualKey).ToString();
        }

        if (virtualKey is >= 0x41 and <= 0x5A)
        {
            return ((char)virtualKey).ToString();
        }

        if (virtualKey is >= 0x60 and <= 0x69)
        {
            return "Num " + (virtualKey - 0x60);
        }

        if (virtualKey is >= 0x70 and <= 0x87)
        {
            return "F" + (virtualKey - 0x6F);
        }

        return "VK 0x" + virtualKey.ToString("X2");
    }

    public static bool TryParse(string? text, out ushort virtualKey)
    {
        virtualKey = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string key = Normalize(text);
        return ParseMap.TryGetValue(key, out virtualKey);
    }

    private static Dictionary<string, ushort> BuildParseMap()
    {
        var map = new Dictionary<string, ushort>(StringComparer.OrdinalIgnoreCase);
        foreach (KeyValuePair<ushort, string> pair in Names)
        {
            map[Normalize(pair.Value)] = pair.Key;
        }

        for (ushort digit = 0x30; digit <= 0x39; digit++)
        {
            map[Normalize(((char)digit).ToString())] = digit;
        }

        for (ushort letter = 0x41; letter <= 0x5A; letter++)
        {
            map[Normalize(((char)letter).ToString())] = letter;
        }

        for (ushort num = 0; num <= 9; num++)
        {
            map[Normalize("Num " + num)] = (ushort)(0x60 + num);
        }

        for (ushort f = 1; f <= 24; f++)
        {
            map[Normalize("F" + f)] = (ushort)(0x6F + f);
        }

        map["esc"] = 0x1B;
        map["return"] = 0x0D;
        map["alt"] = 0xA4;
        map["ctrl"] = 0xA2;
        map["shift"] = 0xA0;
        map["win"] = 0x5B;
        map["leftctrl"] = 0xA2;
        map["rightctrl"] = 0xA3;
        map["leftshift"] = 0xA0;
        map["rightshift"] = 0xA1;
        map["leftalt"] = 0xA4;
        map["rightalt"] = 0xA5;
        return map;
    }

    public static string FromChord(KeyChord chord)
    {
        if (chord.IsEmpty)
        {
            return "—";
        }

        return string.Join("+", chord.VirtualKeys.Select(ToShortName));
    }

    public static bool TryParseChord(string? text, out KeyChord chord)
    {
        chord = KeyChord.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string[] parts = text.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
        {
            return false;
        }

        var keys = new List<ushort>(parts.Length);
        foreach (string part in parts)
        {
            if (!TryParse(part, out ushort virtualKey))
            {
                return false;
            }

            keys.Add(virtualKey);
        }

        chord = new KeyChord(keys);
        return true;
    }

    private static string ToShortName(ushort virtualKey)
        => virtualKey switch
        {
            0xA0 or 0x10 => "Shift",
            0xA1 => "Right Shift",
            0xA2 or 0x11 => "Ctrl",
            0xA3 => "Right Ctrl",
            0xA4 or 0x12 => "Alt",
            0xA5 => "Right Alt",
            0x5B => "Win",
            0x5C => "Right Win",
            _ => FromVirtualKey(virtualKey)
        };

    private static string Normalize(string text)
        => text.Trim().Replace(" ", string.Empty).ToLowerInvariant();
}
