namespace DesktopDeck;

public sealed record PowerChallenge(string WidgetId, string Token);

public sealed class PowerConfirmationGate {
    sealed record Pending(string Session, string WidgetId, long Revision, long Expires);
    readonly Dictionary<string, Pending> pending = [];
    readonly Func<long> clock;
    readonly object gate = new();
    public PowerConfirmationGate(Func<long>? clock = null) {
        this.clock = clock ?? (() => Environment.TickCount64);
    }
    public PowerChallenge Issue(string session, string widget, long revision) {
        lock (gate) {
            foreach (string old in pending.Where(pair => pair.Value.Expires <= clock()
                    || pair.Value.Session == session && pair.Value.WidgetId == widget).Select(pair => pair.Key).ToArray()) {
                pending.Remove(old);
            }
            if (pending.Count >= 8) {
                pending.Remove(pending.Keys.First());
            }
            string token = Guid.NewGuid().ToString("N");
            pending[token] = new(session, widget, revision, clock() + PowerContract.ConfirmationMilliseconds);
            return new(widget, token);
        }
    }
    public bool Consume(string session, string widget, long revision, string token) {
        lock (gate) {
            if (!pending.TryGetValue(token, out var value) || value.Expires <= clock()
                    || value.Session != session || value.WidgetId != widget || value.Revision != revision) {
                return false;
            }
            pending.Remove(token);
            return true;
        }
    }
}
