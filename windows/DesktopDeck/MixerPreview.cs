using System.Drawing.Drawing2D;

namespace DesktopDeck;

// Mirrors Android MixerLayout: column width is 70% of a grid cell, at least 44dp.
public sealed partial class PreviewPainter {
    void DrawMixer(Graphics graphics, RectangleF box, Widget widget, DeckConfig config,
            IReadOnlyDictionary<string, object?> values, Color accent, Func<string, string?>? assetSource) {
        var sessions = Sessions(values);
        var outputs = values.GetValueOrDefault(FeatureContract.AudioOutputs) as IEnumerable<AudioOutputInfo>;
        string title = outputs?.FirstOrDefault(output => output.Selected)?.Name ?? widget.Label;
        Text(graphics, title + " ▾", 16, White,
            new(box.X + 16, box.Y + 3, box.Width - 32, 30), StringAlignment.Near);
        if (sessions.Count == 0) {
            Text(graphics, "Приложения появятся при воспроизведении", 14, Gray, box);
            return;
        }
        float column = MixerPreviewGeometry.ColumnWidth((box.Width + 12) / widget.ColumnSpan);
        float content = column * sessions.Count;
        float start = content < box.Width ? (box.Width - content) / 2 : 0;
        float body = box.Height - 44;
        var saved = graphics.Save();
        try {
            graphics.SetClip(new RectangleF(box.X, box.Y + 36, box.Width, box.Height - 36), CombineMode.Intersect);
            int last = Math.Min(sessions.Count, (int)Math.Ceiling(box.Width / column));
            for (int index = 0; index < last; index++) {
                float center = box.X + start + column * (index + .5f);
                DrawMixerColumn(graphics, box, body, column, center, sessions[index], config, accent, assetSource, widget.UseIndividualColors);
            }
            if (content > box.Width) {
                float width = Math.Max(24, box.Width * box.Width / content);
                Fill(graphics, new(box.X, box.Bottom - 5.5f, width, 3), Color.FromArgb(110, 110, 110), 1.5f);
            }
        } finally {
            graphics.Restore(saved);
        }
    }
    void DrawMixerColumn(Graphics graphics, RectangleF box, float body, float column, float center,
            AudioSessions.SessionInfo session, DeckConfig config, Color accent, Func<string, string?>? assetSource, bool individualColors) {
        var image = MixerImage(config, session.IconId, assetSource);
        Color color = image == null || !individualColors ? accent : MixerPreviewAccent.Read(image, accent);
        float top = box.Y + 36 + body * .20f;
        float bottom = box.Y + 36 + body * .76f;
        float width = Math.Min(30, column * .4f);
        Text(graphics, $"{session.Volume:F0}%", 14, White,
            new(center - column / 2, box.Y + 36 + body * .12f - 12, column, 24));
        Fill(graphics, new(center - width / 2, top, width, bottom - top), Color.FromArgb(42, 42, 42), width / 2);
        float filled = (bottom - top) * Math.Clamp(session.Volume / 100f, 0, 1);
        if (filled > 0) {
            Fill(graphics, new(center - width / 2, bottom - filled, width, filled),
                session.Muted ? Color.FromArgb(110, 110, 110) : color, width / 2);
        }
        float iconY = box.Y + 36 + body * .88f;
        if (image != null) {
            graphics.DrawImage(image, center - 14, iconY - 14, 28, 28);
        } else {
            string name = session.Name.Length <= 10 ? session.Name : session.Name[..10] + "...";
            Text(graphics, name, 12, Gray, new(center - column / 2 + 2, iconY - 12, column - 4, 24));
        }
        if (session.Muted) {
            using var pen = new Pen(Color.FromArgb(248, 113, 113), 3);
            graphics.DrawLine(pen, center - 14, iconY + 14, center + 14, iconY - 14);
        }
    }
    Bitmap? MixerImage(DeckConfig config, string id, Func<string, string?>? assetSource) {
        if (id.Length == 0) {
            return null;
        }
        if (images.TryGetValue(id, out var cached)) {
            return cached;
        }
        config.Icons.TryGetValue(id, out var data);
        data ??= assetSource?.Invoke(id);
        if (data == null) {
            return null;
        }
        if (images.Count >= 64) {
            string oldest = images.Keys.First();
            images[oldest].Dispose();
            images.Remove(oldest);
        }
        using var input = new MemoryStream(Convert.FromBase64String(data));
        using var source = Image.FromStream(input);
        var bitmap = new Bitmap(source);
        images[id] = bitmap;
        return bitmap;
    }
}

public static class MixerPreviewGeometry {
    public static float ColumnWidth(float cellWidth) => Math.Max(44, cellWidth * .7f);
}
