namespace DesktopDeck;

internal class EditorDialog : Form {
    protected readonly EditorPalette Palette;
    protected readonly Panel Body = new() { Dock = DockStyle.Fill, Padding = new(22) };
    protected readonly FlowLayoutPanel Footer = new() { Dock = DockStyle.Bottom, Height = 70, Padding = new(18, 12, 18, 12), FlowDirection = FlowDirection.RightToLeft };
    readonly Icon themedIcon;
    public EditorDialog(EditorPalette palette, string title, string explanation, Size size) {
        Palette = palette;
        Text = title;
        Size = size;
        MinimumSize = size;
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 10);
        BackColor = EditorPalette.Background;
        ForeColor = EditorPalette.Text;
        themedIcon = EditorAppIcon.Create(palette.Accent);
        Icon = themedIcon;
        var heading = new TableLayoutPanel { Dock = DockStyle.Top, Height = 116, Padding = new(22, 14, 22, 10), RowCount = 2 };
        heading.RowStyles.Add(new(SizeType.Absolute, 36));
        heading.RowStyles.Add(new(SizeType.Percent, 100));
        heading.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, Font = new Font(Font.FontFamily, 17, FontStyle.Bold) });
        heading.Controls.Add(new Label { Text = explanation, Dock = DockStyle.Fill, ForeColor = EditorPalette.Muted });
        Controls.Add(Body);
        Controls.Add(Footer);
        Controls.Add(heading);
        HandleCreated += (_, _) => EditorStyle.DarkCaption(this);
    }
    protected EditorButton AddFooter(string title, Action action, bool primary = false, EditorSymbol symbol = EditorSymbol.None) {
        var button = new EditorButton(Palette, title, action) { Width = 172, Height = 42, Primary = primary, Symbol = symbol };
        Footer.Controls.Add(button);
        return button;
    }
    protected override void Dispose(bool disposing) {
        if (disposing) {
            themedIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}
