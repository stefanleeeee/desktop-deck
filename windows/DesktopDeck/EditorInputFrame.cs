using System.ComponentModel;
namespace DesktopDeck;

internal sealed class EditorInputFrame : Panel {
    readonly EditorPalette palette;
    [DefaultValue(EditorSymbol.None)]
    public EditorSymbol LeadingIcon { get; set; }
    public EditorInputFrame(EditorPalette palette, Control input, int width = 260, int height = 44) {
        this.palette = palette;
        Size = new Size(width, height);
        Margin = new Padding(0, 0, 0, 12);
        Padding = new Padding(12, input is TextBox { Multiline: true } ? 9 : 10, 10, 8);
        BackColor = EditorPalette.Surface;
        input.Dock = DockStyle.Fill;
        input.BackColor = BackColor;
        input.ForeColor = EditorPalette.Text;
        if (input is TextBox text) { text.BorderStyle = BorderStyle.None; }
        if (input is NumericUpDown number) { number.BorderStyle = BorderStyle.None; }
        Controls.Add(input);
        input.GotFocus += (_, _) => Invalidate();
        input.LostFocus += (_, _) => Invalidate();
        DoubleBuffered = true;
    }
    protected override void OnPaintBackground(PaintEventArgs e) {
        e.Graphics.Clear(Parent?.BackColor ?? EditorPalette.Background);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var path = PreviewPainter.Round(new(.5f, .5f, Width - 1, Height - 1), 6);
        using var fill = new SolidBrush(EditorPalette.Surface);
        e.Graphics.FillPath(fill, path);
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var path = PreviewPainter.Round(new(.5f, .5f, Width - 1, Height - 1), 6);
        using var pen = new Pen(ContainsFocus ? palette.Accent : EditorPalette.Border, ContainsFocus ? 1.5f : 1);
        e.Graphics.DrawPath(pen, path);
        if (LeadingIcon != EditorSymbol.None) {
            EditorGlyph.Draw(e.Graphics, LeadingIcon, new(12, (Height - 18) / 2f, 18, 18), EditorPalette.Muted);
        }
    }
}
