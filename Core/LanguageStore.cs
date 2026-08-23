using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PadPilot.Core;

public sealed class LanguageStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string? _path;
    private UiLanguage _memory;

    public LanguageStore(string? path = null)
    {
        _path = path ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PadPilot",
            "settings.json");
    }

    private LanguageStore(UiLanguage memory)
    {
        _memory = memory;
    }

    public static LanguageStore Memory(UiLanguage language = UiLanguage.Japanese)
        => new(language);

    public string? PathValue => _path;

    public UiLanguage Load()
    {
        if (_path is null)
        {
            return _memory;
        }

        if (!File.Exists(_path))
        {
            return UiLanguage.Japanese;
        }

        try
        {
            string json = File.ReadAllText(_path);
            SettingsFile? file = JsonSerializer.Deserialize<SettingsFile>(json, JsonOptions);
            return UiLanguages.Parse(file?.Language);
        }
        catch (JsonException)
        {
            return UiLanguage.Japanese;
        }
        catch (IOException)
        {
            return UiLanguage.Japanese;
        }
    }

    public void Save(UiLanguage language)
    {
        _memory = language;
        if (_path is null)
        {
            return;
        }

        string? directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var file = new SettingsFile { Language = UiLanguages.ToStorage(language) };
        File.WriteAllText(_path, JsonSerializer.Serialize(file, JsonOptions));
    }

    private sealed class SettingsFile
    {
        [JsonPropertyName("language")]
        public string Language { get; set; } = "ja";
    }
}
