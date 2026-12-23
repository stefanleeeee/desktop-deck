using System.ComponentModel;
using System.Text.RegularExpressions;

namespace DesktopDeck;

public sealed partial class DeckSettings {
    [Description("Основной цвет оболочки конфигуратора; цвета виджетов задаются отдельно.")]
    public string EditorAccent { get; set; } = EditorPalette.DefaultAccent;
}

public sealed class EditorPalette {
    public const string DefaultAccent = "#FF963F";
    public static readonly Color Background = Color.FromArgb(24, 25, 26);
    public static readonly Color Sidebar = Color.FromArgb(22, 23, 24);
    public static readonly Color Surface = Color.FromArgb(34, 36, 38);
    public static readonly Color Border = Color.FromArgb(62, 64, 67);
    public static readonly Color Text = Color.FromArgb(244, 244, 242);
    public static readonly Color Muted = Color.FromArgb(157, 161, 164);
    public Color Accent { get; private set; } = ColorTranslator.FromHtml(DefaultAccent);
    public static void Validate(string value) {
        if (value == null || !Regex.IsMatch(value, "^#[0-9a-fA-F]{6}$")) {
            throw new InvalidDataException("Основной цвет интерфейса должен иметь формат #RRGGBB.");
        }
    }
    public void SetAccent(string value) {
        Validate(value);
        Accent = ColorTranslator.FromHtml(value);
    }
    public Color AccentSurface => Color.FromArgb(255, (Accent.R + 3 * 28) / 4,
        (Accent.G + 3 * 29) / 4, (Accent.B + 3 * 30) / 4);
    public Color AccentText {
        get {
            static double Linear(byte channel) {
                double value = channel / 255d;
                return value <= .04045 ? value / 12.92 : Math.Pow((value + .055) / 1.055, 2.4);
            }
            double luminance = .2126 * Linear(Accent.R) + .7152 * Linear(Accent.G) + .0722 * Linear(Accent.B);
            return luminance > .179 ? Color.FromArgb(18, 19, 20) : Color.White;
        }
    }
}
