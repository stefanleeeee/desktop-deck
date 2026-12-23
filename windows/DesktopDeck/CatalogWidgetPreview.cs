namespace DesktopDeck;

internal sealed class CatalogWidgetPreview : Control {
    readonly PreviewPainter painter = new();
    readonly DeckScreen screen = new() { Id = "sample", Name = "Пример" };
    readonly DeckConfig config;
    readonly Widget widget;
    public CatalogWidgetPreview(string type) {
        DoubleBuffered = true;
        ResizeRedraw = true;
        widget = WidgetRules.Create(type, screen);
        widget.Label = WidgetNames.Display(type);
        widget.Text = "Первое дело\nВторое дело";
        widget.Completed = [0];
        screen.Widgets.Add(widget);
        config = new DeckConfig { DefaultScreenId = screen.Id, Screens = [screen] };
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        var tile = PreviewPainter.TileBounds(screen, widget);
        float scale = Math.Min((Width - 12) / tile.Width, (Height - 12) / tile.Height);
        float x = (Width - tile.Width * scale) / 2;
        float y = (Height - tile.Height * scale) / 2;
        var saved = e.Graphics.Save();
        e.Graphics.SetClip(new RectangleF(x, y, tile.Width * scale, tile.Height * scale));
        painter.Draw(e.Graphics, new(x - tile.X * scale, y - tile.Y * scale, 1280 * scale, 800 * scale),
            config, screen, Values(), true, null, false);
        e.Graphics.Restore(saved);
    }
    static Dictionary<string, object?> Values() => new() {
        ["cpu"] = 35d, ["gpu"] = 48d, ["ramUsed"] = 8d, ["ramTotal"] = 16d,
        ["volume"] = 60d, ["mediaTitle"] = "Название трека", ["mediaArtist"] = "Исполнитель",
        ["mediaPlaying"] = true, ["micMuted"] = false, ["gameMode"] = false,
        ["disks"] = new List<DiskMetrics.DiskInfo> { new("C:", 1000000000000, 400000000000) },
        ["sessions"] = new List<AudioSessions.SessionInfo> { new("Музыка", 60, false), new("Браузер", 40, false) }
    };
    protected override void Dispose(bool disposing) {
        if (disposing) {
            painter.Dispose();
        }
        base.Dispose(disposing);
    }
}
