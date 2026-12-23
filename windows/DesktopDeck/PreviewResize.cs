namespace DesktopDeck;

sealed partial class Preview {
    int resizeCorner = -1;
    Rectangle originalCells;
    Point resizeStart;

    int HitCorner(Point point) {
        if (Screen == null || Selected == null) {
            return -1;
        }
        var tile = PreviewPainter.TileBounds(Screen, Selected);
        for (int corner = 0; corner < 4; corner++) {
            float x = Area.X + ((corner & 1) == 0 ? tile.Left : tile.Right) * Area.Width / 1280;
            float y = Area.Y + ((corner & 2) == 0 ? tile.Top : tile.Bottom) * Area.Height / 800;
            if (new RectangleF(x - 9, y - 9, 18, 18).Contains(point)) {
                return corner;
            }
        }
        return -1;
    }
    bool BeginCornerResize(Point point) {
        resizeCorner = HitCorner(point);
        if (resizeCorner < 0 || Selected == null) {
            return false;
        }
        originalCells = new(Selected.Column, Selected.Row, Selected.ColumnSpan, Selected.RowSpan);
        resizeStart = point;
        return true;
    }
    Cursor CornerCursor(Point point) {
        int corner = resizing ? resizeCorner : HitCorner(point);
        return corner switch {
            0 or 3 => Cursors.SizeNWSE,
            1 or 2 => Cursors.SizeNESW,
            _ => Cursors.Default
        };
    }
    bool ResizeFromCorner(Point point) {
        if (Screen == null || Selected == null) {
            return false;
        }
        int dx = (int)Math.Round((point.X - resizeStart.X) * Screen.Columns * 1280d / (Area.Width * 1248));
        int dy = (int)Math.Round((point.Y - resizeStart.Y) * Screen.Rows * 800d / (Area.Height * 692));
        int left = originalCells.Left + ((resizeCorner & 1) == 0 ? dx : 0);
        int top = originalCells.Top + ((resizeCorner & 2) == 0 ? dy : 0);
        int right = originalCells.Right + ((resizeCorner & 1) != 0 ? dx : 0);
        int bottom = originalCells.Bottom + ((resizeCorner & 2) != 0 ? dy : 0);
        if (left < 0 || top < 0 || right > Screen.Columns || bottom > Screen.Rows) {
            return false;
        }
        var old = new Rectangle(Selected.Column, Selected.Row, Selected.ColumnSpan, Selected.RowSpan);
        if (old == Rectangle.FromLTRB(left, top, right, bottom)) {
            return false;
        }
        Selected.Column = left;
        Selected.Row = top;
        if (WidgetRules.TryResize(Screen, Selected, right - left, bottom - top)) {
            return true;
        }
        Selected.Column = old.X;
        Selected.Row = old.Y;
        return false;
    }
}
