namespace DesktopDeck;

internal sealed class WidgetCatalog : EditorDialog {
    readonly Action<string> add;
    readonly FlowLayoutPanel cards = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new(0, 8, 0, 0) };
    readonly List<(string Type, Control Card)> entries = [];
    public WidgetCatalog(Action<string> add, EditorPalette palette) : base(palette,
        "Добавить виджет", "Выбери, что нужно. На карточке — пример виджета и короткое объяснение. Размер можно изменить после добавления.", new(940, 780)) {
        this.add = add;
        var search = new TextBox { PlaceholderText = "Найти виджет…", Font = Font };
        var searchFrame = new EditorInputFrame(palette, search, 860, 42) { Dock = DockStyle.Top };
        Body.Controls.Add(cards);
        Body.Controls.Add(searchFrame);
        foreach (string type in Widget.Types) {
            var card = Card(type);
            entries.Add((type, card));
            cards.Controls.Add(card);
        }
        search.TextChanged += (_, _) => {
            foreach (var entry in entries) {
                entry.Card.Visible = WidgetNames.Display(entry.Type).Contains(search.Text, StringComparison.CurrentCultureIgnoreCase)
                    || WidgetDescriptions.For(entry.Type).Contains(search.Text, StringComparison.CurrentCultureIgnoreCase);
            }
        };
        AddFooter("Закрыть", Close);
    }
    Control Card(string type) {
        var card = new Panel { Width = 274, Height = 286, Margin = new(0, 0, 12, 12), BackColor = EditorPalette.Surface, Padding = new(12) };
        var preview = new CatalogWidgetPreview(type) { Dock = DockStyle.Top, Height = 116 };
        var title = new Label { Text = WidgetNames.Display(type), Dock = DockStyle.Top, Height = 44,
            Font = new Font(Font, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        var description = new Label { Text = WidgetDescriptions.For(type), Dock = DockStyle.Fill, ForeColor = EditorPalette.Muted };
        var button = new EditorButton(Palette, "Добавить", () => Add(type)) {
            Dock = DockStyle.Bottom, Height = 38, Symbol = EditorSymbol.Plus, Primary = true
        };
        card.Controls.Add(description);
        card.Controls.Add(title);
        card.Controls.Add(preview);
        card.Controls.Add(button);
        return card;
    }
    void Add(string type) {
        try {
            add(type);
            Close();
        } catch (InvalidDataException error) {
            MessageBox.Show(this, error.Message, FeatureText.NoSpace);
        }
    }
}
