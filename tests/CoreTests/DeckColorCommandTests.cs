using DesktopDeck;
using System.Text.Json;

internal static class DeckColorCommandTests {
    public static void Run() {
        var config = DeckConfig.Defaults();
        DeckColors.Apply(config, "#22AA55");
        config.Validate();
        var restored = config.Clone();
        if (restored.Screens.Any(s => s.Accent != "#22AA55" || s.WidgetAccent != "#22AA55")
            || restored.Screens.SelectMany(s => s.Widgets).Any(w => w.Accent != "#22AA55" || w.UseIndividualColors)) {
            throw new Exception("Bulk color persistence failed");
        }
        restored.Screens[0].Widgets[0].Accent = "#0055FF";
        if (restored.Screens[0].Widgets.Skip(1).Any(w => w.Accent != "#22AA55")) {
            throw new Exception("Individual colors affected other widgets");
        }
        var fake = new FakeDesktop();
        var handler = new DesktopCommandHandler(fake);
        using var message = JsonSerializer.SerializeToDocument(new { value = 0 });
        handler.TryHandle(new Widget { Type = PowerContract.Screenshot }, message.RootElement, []);
        handler.TryHandle(new Widget { Type = PowerContract.Lock }, message.RootElement, []);
        if (handler.TryHandle(new Widget { Type = "label" }, message.RootElement, []) || fake.Shots != 1 || fake.Locks != 1) {
            throw new Exception("Desktop command dispatch failed");
        }
        Console.WriteLine("PASS bulk colors, individual override and desktop commands (fake actions)");
    }
    sealed class FakeDesktop : IDesktopActions {
        public int Shots, Locks;
        public void Screenshot() => Shots++;
        public void Lock() => Locks++;
    }
}
