using System.IO;
using PadPilot.Core;

namespace PadPilot.Tests;

public sealed class LanguageStoreTests
{
    [Fact]
    public void SaveAndLoad_RoundTripEnglish()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "settings.json");
        var store = new LanguageStore(path);
        store.Save(UiLanguage.English);
        Assert.Equal(UiLanguage.English, new LanguageStore(path).Load());
    }

    [Fact]
    public void MissingFile_ReturnsJapanese()
    {
        string path = Path.Combine(Path.GetTempPath(), "PadPilotTests", Guid.NewGuid().ToString("N"), "missing.json");
        Assert.Equal(UiLanguage.Japanese, new LanguageStore(path).Load());
    }
}
