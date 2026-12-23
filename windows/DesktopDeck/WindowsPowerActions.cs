using System.Diagnostics;

namespace DesktopDeck;

public sealed class WindowsPowerActions : IPowerActions {
    public void Shutdown() {
        var start = new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "shutdown.exe")) {
            UseShellExecute = false,
            CreateNoWindow = true
        };
        start.ArgumentList.Add("/s");
        start.ArgumentList.Add("/t");
        start.ArgumentList.Add("0");
        using var process = Process.Start(start) ?? throw new IOException("Не удалось запросить завершение работы Windows.");
    }
    public void Sleep() => WindowsSleep.Suspend();
}
