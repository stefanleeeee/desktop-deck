namespace DesktopDeck;

// Optional fields mirrored by Android DeckColors.java.
public sealed partial class DeckScreen {
    public string Accent { get; set; } = DeckColors.DefaultTabAccent;
    public string WidgetAccent { get; set; } = DeckColors.DefaultWidgetAccent;
}
public sealed partial class Widget {
    public bool UseIndividualColors { get; set; } = true;
    public bool UseMonitorPalette { get; set; }
}
public static class DeckColors {
    public const string DefaultTabAccent = "#C084FC";
    public const string DefaultWidgetAccent = "#A855F7";
    public const string IndividualColorsKey = "useIndividualColors";
    public static void Apply(DeckConfig config, string color) {
        EditorPalette.Validate(color);
        foreach (var screen in config.Screens) {
            screen.Accent = color;
            screen.WidgetAccent = color;
            foreach (var widget in screen.Widgets) {
                widget.Accent = color;
                widget.UseIndividualColors = false;
                widget.UseMonitorPalette = false;
            }
        }
    }
    public static void Validate(DeckScreen screen) {
        EditorPalette.Validate(screen.Accent);
        EditorPalette.Validate(screen.WidgetAccent);
    }
    public static Color TabBackground(Color accent) => Color.FromArgb(
        (accent.R + 3 * 23) / 4, (accent.G + 3 * 23) / 4, (accent.B + 3 * 23) / 4);
}
