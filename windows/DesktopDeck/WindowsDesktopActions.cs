using System.Drawing.Imaging;

namespace DesktopDeck;

public sealed class WindowsDesktopActions : IDesktopActions {
    public void Screenshot() {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            "Desktop Deck", "Screenshots", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff") + "_" + Guid.NewGuid().ToString("N")[..6]);
        Directory.CreateDirectory(folder);
        int index = 0;
        foreach (var screen in System.Windows.Forms.Screen.AllScreens) {
            var bounds = screen.Bounds;
            using var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(bitmap)) {
                graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);
            }
            bitmap.Save(Path.Combine(folder, $"Monitor-{++index}.png"), ImageFormat.Png);
        }
    }
    public void Lock() => ActionEngine.Execute(new DeckAction { Kind = "lock", Name = "Блокировка сеанса" });
}
