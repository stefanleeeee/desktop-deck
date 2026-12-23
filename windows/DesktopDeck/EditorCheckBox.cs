namespace DesktopDeck;

internal sealed class EditorCheckBox : CheckBox {
    readonly EditorPalette palette;
    public EditorCheckBox(EditorPalette palette, string text, bool value) {
        this.palette = palette;
        Text = text;
        Checked = value;
        AutoSize = false;
        Size = new Size(260, 34);
        Margin = new Padding(0, 0, 0, 4);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
    protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var box = new RectangleF(1, (Height - 20) / 2f, 20, 20);
        using var shape = PreviewPainter.Round(box, 4);
        using var fill = new SolidBrush(Checked ? palette.Accent : EditorPalette.Surface);
        using var outline = new Pen(Checked ? palette.Accent : Color.FromArgb(130, 133, 136), 1.2f);
        g.FillPath(fill, shape);
        g.DrawPath(outline, shape);
        if (Checked) {
            using var check = new Pen(palette.AccentText, 2) {
                StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round
            };
            g.DrawLines(check, new PointF[] { new(6, box.Y + 10), new(10, box.Y + 14), new(17, box.Y + 6) });
        }
        TextRenderer.DrawText(g, Text, Font, new Rectangle(33, 0, Width - 34, Height),
            Enabled ? EditorPalette.Text : EditorPalette.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        if (Focused && ShowFocusCues) { ControlPaint.DrawFocusRectangle(g, ClientRectangle); }
    }
}
