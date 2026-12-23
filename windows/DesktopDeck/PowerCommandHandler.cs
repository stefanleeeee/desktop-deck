using System.Text.Json;

namespace DesktopDeck;

public interface IPowerActions {
    void Shutdown();
    void Sleep();
    void Restart();
}

public sealed class PowerCommandHandler(IPowerActions actions, PowerConfirmationGate? confirmations = null) {
    readonly PowerConfirmationGate confirmations = confirmations ?? new();
    public bool TryHandle(Widget widget, JsonElement message, Dictionary<string, object?> response) {
        if (!PowerContract.IsPower(widget.Type)) {
            return false;
        }
        if (message.GetProperty(FeatureContract.Value).GetDouble() != 0) {
            throw new InvalidDataException("Недопустимое значение команды питания.");
        }
        string operation = message.GetProperty(FeatureContract.Operation).GetString() ?? "";
        string session = message.GetProperty(PowerContract.Session).GetString() ?? "";
        long revision = message.GetProperty(PowerContract.Revision).GetInt64();
        if ((widget.Type is PowerContract.Shutdown or PowerContract.Restart) && operation == PowerContract.RequestShutdown) {
            response[PowerContract.Confirmation] = confirmations.Issue(session, widget.Id, revision);
            return true;
        }
        if ((widget.Type is PowerContract.Shutdown or PowerContract.Restart) && operation == PowerContract.ConfirmShutdown) {
            string token = message.GetProperty(FeatureContract.Application).GetString() ?? "";
            if (!confirmations.Consume(session, widget.Id, revision, token)) {
                throw new InvalidOperationException("Подтверждение устарело. Нажми кнопку ещё раз.");
            }
            if (widget.Type == PowerContract.Restart) {
                actions.Restart();
            } else {
                actions.Shutdown();
            }
            return true;
        }
        if (widget.Type == PowerContract.Sleep && operation == PowerContract.SleepNow) {
            actions.Sleep();
            return true;
        }
        throw new InvalidDataException("Недопустимая команда питания.");
    }
}
