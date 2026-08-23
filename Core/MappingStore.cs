using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PadPilot.Core;

public sealed class MappingStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string _path;

    public MappingStore(string? path = null)
    {
        _path = path ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PadPilot",
            "mapping.json");
    }

    public string PathValue => _path;

    public MappingTable Load()
    {
        if (!File.Exists(_path))
        {
            return new MappingTable();
        }

        try
        {
            string json = File.ReadAllText(_path);
            MappingFile? file = JsonSerializer.Deserialize<MappingFile>(json, JsonOptions);
            var table = new MappingTable();
            if (file?.Keys is null)
            {
                return table;
            }

            foreach (KeyValuePair<string, string> pair in file.Keys)
            {
                if (Enum.TryParse(pair.Key, ignoreCase: true, out PadButton button)
                    && BoundAction.TryParse(pair.Value, out BoundAction action))
                {
                    table.Set(button, action);
                }
            }

            return table;
        }
        catch (JsonException)
        {
            return new MappingTable();
        }
        catch (IOException)
        {
            return new MappingTable();
        }
    }

    public void Save(MappingTable table)
    {
        string? directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var file = new MappingFile
        {
            Version = 3,
            Keys = table.Items.ToDictionary(
                pair => pair.Key.ToString(),
                pair => pair.Value.ToStorage())
        };
        File.WriteAllText(_path, JsonSerializer.Serialize(file, JsonOptions));
    }

    private sealed class MappingFile
    {
        [JsonPropertyName("version")]
        public int Version { get; set; } = 1;

        [JsonPropertyName("keys")]
        public Dictionary<string, string> Keys { get; set; } = new();
    }
}
