namespace PadPilot.Core;

public enum UiLanguage
{
    Japanese,
    English
}

public static class UiLanguages
{
    public static string ToStorage(UiLanguage language)
        => language == UiLanguage.English ? "en" : "ja";

    public static UiLanguage Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return UiLanguage.Japanese;
        }

        return text.Trim().ToLowerInvariant() switch
        {
            "en" or "english" => UiLanguage.English,
            _ => UiLanguage.Japanese
        };
    }
}
