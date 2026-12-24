using System.Drawing.Drawing2D;

namespace DesktopDeck;

internal static class ControlIconPainter {
    public static void Draw(Graphics graphics, string type, float x, float y, float size, Color color, bool muted) {
        var saved = graphics.Save();
        try {
            graphics.TranslateTransform(x, y);
            graphics.ScaleTransform(size / 32, size / 32);
            using var pen = new Pen(color, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            if (type == PowerContract.Mute) {
                graphics.DrawArc(pen, -11, -12, 22, 24, 180, 180);
                using var left = PreviewPainter.Round(new(-13, -1, 6, 13), 3);
                using var right = PreviewPainter.Round(new(7, -1, 6, 13), 3);
                graphics.DrawPath(pen, left);
                graphics.DrawPath(pen, right);
            } else if (type == PowerContract.Microphone) {
                using var capsule = PreviewPainter.Round(new(-5, -13, 10, 20), 5);
                graphics.DrawPath(pen, capsule);
                graphics.DrawArc(pen, -10, -9, 20, 20, 0, 180);
                graphics.DrawLine(pen, 0, 11, 0, 15);
                graphics.DrawLine(pen, -5, 15, 5, 15);
            } else if (type == PowerContract.Screenshot) {
                graphics.DrawRectangle(pen, -14, -10, 28, 20);
                graphics.DrawEllipse(pen, -6, -6, 12, 12);
            } else if (type == PowerContract.Lock) {
                graphics.DrawArc(pen, -7, -15, 14, 22, 180, 180);
                graphics.DrawRectangle(pen, -11, -4, 22, 18);
            } else if (type == PowerContract.Restart) {
                graphics.DrawArc(pen, -12, -12, 24, 24, -70, 290);
                graphics.DrawLines(pen, new PointF[] { new(5, -15), new(11, -10), new(5, -6) });
            } else if (type == PowerContract.Shutdown) {
                graphics.DrawArc(pen, -12, -12, 24, 24, -55, 290);
                graphics.DrawLine(pen, 0, -15, 0, -2);
            } else if (type == PowerContract.Sleep) {
                using var moon = new GraphicsPath();
                moon.AddArc(-14, -14, 28, 28, -117.36f, -215.28f);
                moon.AddArc(-8, -20, 28, 28, 62.64f, 144.72f);
                moon.CloseFigure();
                var bounds = moon.GetBounds();
                using var center = new Matrix();
                center.Translate(-(bounds.Left + bounds.Right) / 2, -(bounds.Top + bounds.Bottom) / 2);
                moon.Transform(center);
                graphics.DrawPath(pen, moon);
            }
            if (muted) {
                using var slash = new Pen(Color.FromArgb(248, 113, 113), 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                graphics.DrawLine(slash, -13, 13, 13, -13);
            }
        } finally {
            graphics.Restore(saved);
        }
    }
}
