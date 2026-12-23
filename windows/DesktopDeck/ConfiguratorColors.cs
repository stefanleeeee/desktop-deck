namespace DesktopDeck;

public sealed partial class Configurator {
    void ColorAllWidgets() {
        using var dialog = new ColorDialog { Color = ColorTranslator.FromHtml(Screen?.WidgetAccent ?? DeckColors.DefaultWidgetAccent), FullOpen = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) {
            return;
        }
        DeckColors.Apply(draft, $"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}");
        Changed();
        ShowSelection();
        preview.Invalidate();
        result.Text = "Цвет всех виджетов и вкладок изменён. Нажми «Применить».";
    }
    void ColorScreenTab(DeckScreen screen) {
        using var dialog = new ColorDialog { Color = ColorTranslator.FromHtml(screen.Accent), FullOpen = true };
        if (dialog.ShowDialog(this) == DialogResult.OK) {
            screen.Accent = $"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}";
            Changed();
            preview.Invalidate();
        }
    }
}
