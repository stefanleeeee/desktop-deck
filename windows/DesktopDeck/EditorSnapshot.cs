namespace DesktopDeck;

// Offscreen UI review only. Does not show a window, connect a device or execute actions.
internal static class EditorSnapshot {
    public static void Render(string profilePath, string outputPath, int width, int height) {
        var config = ConfigStore.Read(profilePath);
        config.Validate();
        string folder = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(outputPath))!, "snapshot-profile-" + Guid.NewGuid().ToString("N"));
        var store = new ConfigStore(folder);
        store.Save(config);
        using var runtime = new DeckRuntime(store, startTransport: false);
        using var form = new Configurator(runtime);
        form.ClientSize = new Size(Math.Clamp(width, 1200, 2400), Math.Clamp(height, 680, 1500));
        form.PrepareEditorSnapshot();
        form.CreateControl();
        form.PerformLayout();
        Layout(form);
        using var image = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
        form.Controls[0].DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath))!);
        image.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
    }
    static void Layout(Control control) {
        _ = control.Handle;
        control.PerformLayout();
        foreach (Control child in control.Controls) { Layout(child); }
    }
}

public sealed partial class Configurator {
    internal void PrepareEditorSnapshot() {
        var system = Screen?.Widgets.FirstOrDefault(w => w.Type == "system_monitor");
        if (system != null) { widgets.SelectedItem = system; }
        status.Text = "Предпросмотр интерфейса · демо-данные";
        result.Text = "Демонстрационные данные · виджеты без изменений";
        preview.StateSource = () => new Dictionary<string, object?> {
            ["cpu"] = 32d, ["gpu"] = 46d, ["ramUsed"] = 8.6d, ["ramTotal"] = 16d,
            ["cpuGhz"] = 4.2d, ["volume"] = 50d, ["micMuted"] = false, ["muted"] = false,
            ["mediaTitle"] = "Текущий трек", ["mediaArtist"] = "Музыкальный плеер", ["mediaPlaying"] = true,
            ["disks"] = new List<DiskMetrics.DiskInfo> {
                new("C:", 1000000000000, 400000000000), new("D:", 256000000000, 64000000000),
                new("E:", 512000000000, 110000000000), new("Q:", 256000000000, 156000000000)
            },
            ["sessions"] = new List<AudioSessions.SessionInfo> {
                new("Discord", 70, false), new("Browser", 45, false), new("Music", 85, false)
            }
        };
        preview.Invalidate();
        ShowSelection();
    }
}
