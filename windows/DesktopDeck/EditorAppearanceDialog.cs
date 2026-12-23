namespace DesktopDeck;

internal sealed class EditorAppearanceDialog : Form {
    readonly EditorPalette palette = new();
    readonly EditorButton example;
    readonly Label value = new() { AutoSize = true, ForeColor = EditorPalette.Muted };
    public string Accent { get; private set; }
    public EditorAppearanceDialog(string accent) {
        Accent = accent;
        palette.SetAccent(accent);
        Text = "Оформление конфигуратора";
        ClientSize = new Size(470, 370);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        Font = new Font("Segoe UI", 10.5f);
        var flow = new FlowLayoutPanel {
            Dock = DockStyle.Fill, Padding = new Padding(24), FlowDirection = FlowDirection.TopDown, WrapContents = false
        };
        Controls.Add(flow);
        flow.Controls.Add(new Label { Text = "Основной цвет", Font = new Font(Font, FontStyle.Bold), AutoSize = true, Margin = new(0, 0, 0, 18) });
        var swatches = new FlowLayoutPanel { Width = 420, Height = 48, Margin = new(0, 0, 0, 12) };
        foreach (string color in new[] { "#FF963F", "#60A5FA", "#FACC15", "#34D399", "#F472B6", "#A78BFA", "#F87171" }) {
            var swatch = new Button { Width = 44, Height = 36, BackColor = ColorTranslator.FromHtml(color), FlatStyle = FlatStyle.Flat, Tag = EditorStyle.PreserveColorTag, Margin = new(0, 0, 10, 0) };
            swatch.FlatAppearance.BorderSize = 0;
            swatch.Click += (_, _) => SelectColor(color);
            swatches.Controls.Add(swatch);
        }
        flow.Controls.Add(swatches);
        var custom = new EditorButton(palette, "Выбрать свой цвет…", PickColor) { Width = 260, Margin = new(0, 0, 0, 14) };
        flow.Controls.Add(custom);
        flow.Controls.Add(value);
        flow.Controls.Add(new Label { Text = "Цвет виджетов сохраняется. Оформление сохранится после «Применить».", MaximumSize = new(410, 0), AutoSize = true, ForeColor = EditorPalette.Muted, Margin = new(0, 10, 0, 16) });
        example = new EditorButton(palette, "Готово", () => { DialogResult = DialogResult.OK; Close(); }) { Primary = true, Width = 160 };
        flow.Controls.Add(example);
        SelectColor(accent);
        EditorStyle.Apply(this, palette);
        AcceptButton = example;
    }
    void PickColor() {
        using var dialog = new ColorDialog { Color = palette.Accent, FullOpen = true };
        if (dialog.ShowDialog(this) == DialogResult.OK) { SelectColor($"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}"); }
    }
    void SelectColor(string color) {
        Accent = color;
        palette.SetAccent(color);
        value.Text = color.ToUpperInvariant();
        Invalidate(true);
    }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); EditorStyle.DarkCaption(this); }
}
