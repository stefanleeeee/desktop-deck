namespace DesktopDeck;

internal sealed class EditorIconCache : IDisposable {
    readonly Dictionary<string, Bitmap> icons = [];
    public Bitmap? Get(string id, string? encoded) {
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(encoded)) {
            return null;
        }
        if (icons.TryGetValue(id, out var cached)) {
            return cached;
        }
        if (icons.Count >= 64) {
            Dispose();
        }
        try {
            using var stream = new MemoryStream(Convert.FromBase64String(encoded));
            using var image = Image.FromStream(stream);
            var bitmap = new Bitmap(image, 32, 32);
            icons[id] = bitmap;
            return bitmap;
        } catch (Exception error) when (error is FormatException or ArgumentException or OutOfMemoryException) {
            return null;
        }
    }
    public void Dispose() {
        foreach (var icon in icons.Values) {
            icon.Dispose();
        }
        icons.Clear();
    }
}
