using DesktopDeck;
using System.Text.Json;

internal static class PowerButtonTests {
    static void Check(bool value) {
        if (!value) {
            throw new Exception("Compact/power button regression failed");
        }
    }
    public static void Run() {
        LastFreeCell();
        foreach (string type in new[] { "action_button", PowerContract.Mute, PowerContract.Microphone, PowerContract.Shutdown, PowerContract.Sleep, PowerContract.Restart, PowerContract.Lock, PowerContract.Screenshot }) {
            var screen = new DeckScreen { Columns = 24, Rows = 16 };
            var widget = WidgetRules.Create(type, screen);
            Check(widget.ColumnSpan == 1 && widget.RowSpan == 1 && !ActionButtonLayout.ShowLabel(widget));
            WidgetRules.ValidateMinimum(screen, widget);
            Check(WidgetRules.TryResize(screen, widget, 3, 3));
            Check(WidgetRules.TryResize(screen, widget, 1, 1));
        }
        Confirmation();
        Console.WriteLine("PASS last free app cell, compact controls and power confirmation (fake power actions only)");
    }
    static void LastFreeCell() {
        var screen = new DeckScreen { Columns = 2, Rows = 2 };
        foreach (var position in new[] { (0, 0), (1, 0), (0, 1) }) {
            screen.Widgets.Add(new Widget { Type = "label", Column = position.Item1, Row = position.Item2, ColumnSpan = 1, RowSpan = 1 });
        }
        var app = WidgetRules.Create("action_button", screen);
        WidgetRules.Place(screen, app, 0, 0);
        Check(app.Column == 1 && app.Row == 1 && app.ColumnSpan == 1 && app.RowSpan == 1);
    }
    static JsonDocument Message(string operation, string token = "", string session = "session1", long revision = 1) =>
        JsonSerializer.SerializeToDocument(new { operation, application = token, session, revision, value = 0 });
    static void Confirmation() {
        long clock = 0;
        var fake = new FakePower();
        var handler = new PowerCommandHandler(fake, new PowerConfirmationGate(() => clock));
        var shutdown = new Widget { Id = "shutdown1", Type = PowerContract.Shutdown };
        var response = new Dictionary<string, object?>();
        using var request = Message(PowerContract.RequestShutdown);
        Check(handler.TryHandle(shutdown, request.RootElement, response) && fake.Shutdowns == 0);
        var challenge = (PowerChallenge)response[PowerContract.Confirmation]!;
        using var wrongSession = Message(PowerContract.ConfirmShutdown, challenge.Token, "session2");
        Reject(() => handler.TryHandle(shutdown, wrongSession.RootElement, []));
        using var wrongRevision = Message(PowerContract.ConfirmShutdown, challenge.Token, revision: 2);
        Reject(() => handler.TryHandle(shutdown, wrongRevision.RootElement, []));
        using var confirm = Message(PowerContract.ConfirmShutdown, challenge.Token);
        Check(handler.TryHandle(shutdown, confirm.RootElement, []) && fake.Shutdowns == 1);
        Reject(() => handler.TryHandle(shutdown, confirm.RootElement, []));
        var restart = new Widget { Id = "restart1", Type = PowerContract.Restart };
        handler.TryHandle(restart, request.RootElement, response);
        var restartChallenge = (PowerChallenge)response[PowerContract.Confirmation]!;
        Check(fake.Restarts == 0);
        using var restartConfirm = Message(PowerContract.ConfirmShutdown, restartChallenge.Token);
        handler.TryHandle(restart, restartConfirm.RootElement, []);
        Check(fake.Restarts == 1);
        Reject(() => handler.TryHandle(restart, restartConfirm.RootElement, []));
        handler.TryHandle(shutdown, request.RootElement, response);
        challenge = (PowerChallenge)response[PowerContract.Confirmation]!;
        clock += PowerContract.ConfirmationMilliseconds + 1;
        using var expired = Message(PowerContract.ConfirmShutdown, challenge.Token);
        Reject(() => handler.TryHandle(shutdown, expired.RootElement, []));
        var sleep = new Widget { Type = PowerContract.Sleep };
        using var sleepRequest = Message(PowerContract.SleepNow);
        Check(handler.TryHandle(sleep, sleepRequest.RootElement, []) && fake.Sleeps == 1 && fake.Shutdowns == 1);
    }
    static void Reject(Action action) {
        bool rejected = false;
        try {
            action();
        } catch (InvalidOperationException) {
            rejected = true;
        }
        Check(rejected);
    }
    sealed class FakePower : IPowerActions {
        public int Shutdowns;
        public int Sleeps;
        public void Shutdown() => Shutdowns++;
        public void Sleep() => Sleeps++;
        public int Restarts;
        public void Restart() => Restarts++;
    }
}
