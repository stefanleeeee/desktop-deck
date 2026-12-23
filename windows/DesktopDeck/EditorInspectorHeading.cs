namespace DesktopDeck;

internal sealed class EditorInspectorHeading : Control {
    public EditorPalette? Palette;
    public EditorSymbol Symbol = EditorSymbol.Grid;
    public EditorInspectorHeading() { DoubleBuffered = true; }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        EditorGlyph.Draw(e.Graphics, Symbol, new(22, (Height - 26) / 2f, 26, 26),
            Palette?.Accent ?? Color.FromArgb(255, 150, 63));
        TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(62, 0, Math.Max(0, Width - 78), Height),
            EditorPalette.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
