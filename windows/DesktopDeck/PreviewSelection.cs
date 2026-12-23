namespace DesktopDeck;

sealed partial class Preview {
    void DrawEditorSelection(Graphics graphics) {
        if (Selected == null || Screen == null) { return; }
        var widget = PreviewPainter.TileBounds(Screen, Selected);
        var box = new RectangleF(Area.X + widget.X * Area.Width / 1280,
            Area.Y + widget.Y * Area.Height / 800, widget.Width * Area.Width / 1280,
            widget.Height * Area.Height / 800);
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var shape = PreviewPainter.Round(box, Math.Min(18, box.Height / 5));
        using var outline = new Pen(SelectionAccent, 2);
        graphics.DrawPath(outline, shape);
        var handle = ResizeHandle();
        var visible = new RectangleF(handle.Right - 11, handle.Bottom - 11, 9, 9);
        using var fill = new SolidBrush(EditorPalette.Text);
        graphics.FillRectangle(fill, visible);
        using var border = new Pen(SelectionAccent);
        graphics.DrawRectangle(border, visible.X, visible.Y, visible.Width, visible.Height);
    }
}
