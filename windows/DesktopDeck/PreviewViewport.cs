namespace DesktopDeck;

internal sealed class PreviewViewport : Panel {
    readonly TabletFrame frame;
    public PreviewViewport(Control preview) {
        DoubleBuffered = true;
        AutoScroll = false;
        BackColor = EditorPalette.Background;
        Dock = DockStyle.Fill;
        frame = new TabletFrame { Padding = new Padding(13, 18, 13, 13) };
        preview.Dock = DockStyle.Fill;
        frame.Controls.Add(preview);
        Controls.Add(frame);
    }
    protected override void OnSizeChanged(EventArgs e) {
        base.OnSizeChanged(e);
        if (frame != null) { ArrangeFrame(); }
    }
    void ArrangeFrame() {
        float availableWidth = Math.Max(80, ClientSize.Width - 32);
        float availableHeight = Math.Max(60, ClientSize.Height - 30);
        float fit = Math.Min(availableWidth, (availableHeight - 31) * 1.6f + 26);
        int width = Math.Max(80, (int)fit);
        int height = Math.Max(60, (int)((width - 26) / 1.6f + 31));
        frame.Bounds = new Rectangle((ClientSize.Width - width) / 2,
            (ClientSize.Height - height) / 2, width, height);
    }
    sealed class TabletFrame : Panel {
        public TabletFrame() {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(12, 13, 14);
        }
        protected override void OnPaintBackground(PaintEventArgs e) {
            e.Graphics.Clear(Parent?.BackColor ?? EditorPalette.Background);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var shape = PreviewPainter.Round(new(1.5f, 1.5f, Width - 3, Height - 3), 24);
            using var fill = new SolidBrush(BackColor);
            e.Graphics.FillPath(fill, shape);
        }
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var outer = PreviewPainter.Round(new(1.5f, 1.5f, Width - 3, Height - 3), 24);
            using var border = new Pen(Color.FromArgb(102, 105, 108), 2);
            g.DrawPath(border, outer);
            using var inner = PreviewPainter.Round(new(5, 5, Width - 10, Height - 10), 21);
            using var innerBorder = new Pen(Color.FromArgb(45, 47, 50));
            g.DrawPath(innerBorder, inner);
            using var lens = new SolidBrush(Color.FromArgb(51, 57, 65));
            g.FillEllipse(lens, Width / 2 - 2, 8, 4, 4);
        }
    }
}
