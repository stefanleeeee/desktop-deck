using DesktopDeck;
using System.Text.Json;

internal static class EditorThemeTests {
    public static void Run() {
        var config = DeckConfig.Defaults();
        string before = JsonSerializer.Serialize(config.Tablet(), DeckConfig.Json);
        config.Settings.EditorAccent = "#60A5FA";
        config.Validate();
        string after = JsonSerializer.Serialize(config.Tablet(), DeckConfig.Json);
        if (before != after || config.Clone().Settings.EditorAccent != "#60A5FA") {
            throw new Exception("Editor theme changed tablet widgets or failed to persist");
        }
        var palette = new EditorPalette();
        palette.SetAccent("#0000FF");
        if (palette.AccentText != System.Drawing.Color.White) { throw new Exception("Blue accent needs a light caption"); }
        palette.SetAccent("#FFFF00");
        if (palette.AccentText.R > 128) { throw new Exception("Yellow accent needs a dark caption"); }
        config.Settings.EditorAccent = "not-a-color";
        bool rejected = false;
        try { config.Validate(); }
        catch (InvalidDataException) { rejected = true; }
        if (!rejected) { throw new Exception("Invalid editor accent was accepted"); }
        Console.WriteLine("PASS editor accent persistence and unchanged tablet configuration");
    }
}
