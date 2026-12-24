namespace DesktopDeck;

// Mirrored by Android MonitorColors.java.
internal static class MonitorColors {
    public static Color For(string type) => type switch {
        "cpu_monitor" => Color.FromArgb(217, 70, 239),
        "gpu_monitor" => Color.FromArgb(103, 232, 249),
        _ => Color.FromArgb(163, 230, 53)
    };
}
