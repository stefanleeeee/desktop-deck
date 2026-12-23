using System.Diagnostics;

namespace DesktopDeck;

public sealed class WindowsPowerActions : IPowerActions {
    public void Shutdown() => Request("/s", "0");
    public void Restart() => Request("/r", "0");
    static void Request(string mode, string delay) {
        var start = new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "shutdown.exe")) {
            UseShellExecute = false,
            CreateNoWindow = true
        };
        start.ArgumentList.Add(mode);
        start.ArgumentList.Add("/t");
        start.ArgumentList.Add(delay);
        using var process = Process.Start(start) ?? throw new IOException("Не удалось запросить завершение работы Windows.");
    }
    public void Sleep() => WindowsSleep.Suspend();
}
