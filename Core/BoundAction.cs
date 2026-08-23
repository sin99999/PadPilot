namespace PadPilot.Core;

public sealed class BoundAction
{
    private BoundAction(KeyChord? chord, SpecialAction? special)
    {
        Chord = chord;
        Special = special;
    }

    public KeyChord? Chord { get; }

    public SpecialAction? Special { get; }

    public bool IsEmpty => Special is null && (Chord is null || Chord.IsEmpty);

    public static BoundAction FromKeyboard(KeyChord chord) => new(chord, null);

    public static BoundAction FromSpecial(SpecialAction special) => new(null, special);

    public string ToStorage()
        => Special is { } special ? SpecialActions.ToToken(special) : KeyDisplay.FromChord(Chord ?? KeyChord.Empty);

    public string ToFieldText() => ToFieldText(UiLanguage.Japanese);

    public string ToFieldText(UiLanguage language)
        => Special is { } special
            ? SpecialActions.ToFieldText(special, language)
            : KeyDisplay.FromChord(Chord ?? KeyChord.Empty);

    public string ToToolTip() => ToToolTip(UiLanguage.Japanese);

    public string ToToolTip(UiLanguage language)
        => Special is { } special
            ? SpecialActions.ToDisplay(special, language)
            : KeyDisplay.FromChord(Chord ?? KeyChord.Empty);

    public static bool TryParse(string? text, out BoundAction action)
    {
        if (SpecialActions.TryParse(text, out SpecialAction special))
        {
            action = FromSpecial(special);
            return true;
        }

        if (KeyDisplay.TryParseChord(text, out KeyChord chord) && !chord.IsEmpty)
        {
            action = FromKeyboard(chord);
            return true;
        }

        action = FromKeyboard(KeyChord.Empty);
        return false;
    }
}
