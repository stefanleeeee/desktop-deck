using System.Text.Json;

namespace DesktopDeck;

public interface IDesktopActions {
    void Screenshot();
    void Lock();
}
public sealed class DesktopCommandHandler(IDesktopActions actions) {
    public bool TryHandle(Widget widget, JsonElement message, Dictionary<string, object?> response) {
        if (widget.Type is not (PowerContract.Screenshot or PowerContract.Lock)) {
            return false;
        }
        if (message.GetProperty(FeatureContract.Value).GetDouble() != 0) {
            throw new InvalidDataException("Недопустимое значение команды.");
        }
        if (widget.Type == PowerContract.Screenshot) {
            actions.Screenshot();
        } else {
            actions.Lock();
        }
        return true;
    }
}
