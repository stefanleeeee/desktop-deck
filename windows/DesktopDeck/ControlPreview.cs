namespace DesktopDeck;

internal static class ControlPreview {
    public static void Draw(Graphics graphics, RectangleF bounds, Widget widget,
            IReadOnlyDictionary<string, object?> values, Color accent) {
        float size = ActionButtonLayout.IconSize(widget, bounds.Width, bounds.Height);
        float x = bounds.X + bounds.Width / 2;
        float y = bounds.Y + bounds.Height * ActionButtonLayout.CenterFraction(widget);
        using var background = new SolidBrush(Color.FromArgb(40, 40, 40));
        graphics.FillEllipse(background, x - size / 2 - 2, y - size / 2 - 2, size + 4, size + 4);
        string key = widget.Type == PowerContract.Mute ? "muted" : "micMuted";
        bool muted = widget.Type is PowerContract.Mute or PowerContract.Microphone
            && values.GetValueOrDefault(key) is true;
        ControlIconPainter.Draw(graphics, widget.Type, x, y, size * .65f, accent, muted);
        if (!ActionButtonLayout.Compact(widget)) {
            if (widget.ShowLabel) {
                Text(graphics, widget.Label, 17, Color.WhiteSmoke,
                    new(bounds.X + 6, bounds.Y + bounds.Height * .57f, bounds.Width - 12, bounds.Height * .23f));
            }
            if (widget.Type is PowerContract.Mute or PowerContract.Microphone) {
                string status = values.GetValueOrDefault(key) is bool ? muted ? "MUTED" : "ON" : "N/A";
                Text(graphics, status, 16, Color.FromArgb(153, 153, 153),
                    new(bounds.X + 6, bounds.Bottom - bounds.Height * .24f, bounds.Width - 12, bounds.Height * .22f));
            }
        }
    }
    static void Text(Graphics graphics, string text, float size, Color color, RectangleF box) {
        using var font = new Font("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(color);
        using var format = new StringFormat {
            Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap
        };
        graphics.DrawString(text, font, brush, box, format);
    }
}
