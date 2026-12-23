namespace DesktopDeck;

internal sealed class PreviewViewport : Panel {
    readonly TabletFrame frame;
    public int ZoomPercent { get; private set; } = 100;
    public PreviewViewport(Control preview) {
        DoubleBuffered = true;
        AutoScroll = true;
        BackColor = EditorPalette.Background;
        Dock = DockStyle.Fill;
        frame = new TabletFrame { Padding = new Padding(13, 18, 13, 13) };
        preview.Dock = DockStyle.Fill;
        frame.Controls.Add(preview);
        Controls.Add(frame);
    }
    public void Zoom(int value) {
        ZoomPercent = Math.Clamp(value, 50, 200);
        AutoScrollPosition = Point.Empty;
        ArrangeFrame();
    }
    protected override void OnSizeChanged(EventArgs e) {
        base.OnSizeChanged(e);
        if (frame != null) { ArrangeFrame(); }
    }
    void ArrangeFrame() {
        float availableWidth = Math.Max(80, ClientSize.Width - 32);
        float availableHeight = Math.Max(60, ClientSize.Height - 30);
        float fit = Math.Min(availableWidth, (availableHeight - 31) * 1.6f + 26);
        int width = Math.Max(80, (int)(fit * ZoomPercent / 100));
        int height = Math.Max(60, (int)((width - 26) / 1.6f + 31));
        AutoScrollMinSize = new Size(width + 32, height + 30);
        frame.Bounds = new Rectangle(Math.Max(16, (ClientSize.Width - width) / 2) + AutoScrollPosition.X,
            Math.Max(14, (ClientSize.Height - height) / 2) + AutoScrollPosition.Y, width, height);
    }
    sealed class TabletFrame : Panel {
        public TabletFrame() { DoubleBuffered = true; BackColor = Color.FromArgb(12, 13, 14); }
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
