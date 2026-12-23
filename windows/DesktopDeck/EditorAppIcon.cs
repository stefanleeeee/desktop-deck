using System.Runtime.InteropServices;

namespace DesktopDeck;

internal static class EditorAppIcon {
    public static Icon Create(Color accent) {
        using var bitmap = new Bitmap(64, 64);
        using (var graphics = Graphics.FromImage(bitmap)) {
            graphics.Clear(Color.Transparent);
            EditorGlyph.Draw(graphics, EditorSymbol.Layers, new(4, 4, 56, 56), accent);
        }
        var handle = bitmap.GetHicon();
        try {
            using var source = Icon.FromHandle(handle);
            return (Icon)source.Clone();
        } finally {
            DestroyIcon(handle);
        }
    }
    [DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr handle);
}
