namespace DesktopDeck;

// Keep in sync with Android ActionButtonLayout.java.
public static class ActionButtonLayout {
    public const string Type = "action_button";
    public const int CompactMinimum = 24;
    public static bool Compact(Widget widget) => widget.Type == Type
        && widget.ColumnSpan == 1 && widget.RowSpan == 1;
    public static bool ShowLabel(Widget widget) => widget.ShowLabel && !Compact(widget);
    public static (int Width, int Height) Minimum(Widget widget) => Compact(widget)
        ? (CompactMinimum, CompactMinimum) : widget.ShowLabel ? (72, 96) : (56, 56);
    public static float CenterFraction(Widget widget) => widget.Type == Type && !ShowLabel(widget) ? .5f : .36f;
    public static float IconSize(Widget widget, float width, float height) => widget.Type == Type
        ? Math.Clamp(Math.Min(width, height) - 12, 8, 48) : 48;
    public static string LabelOption(Widget widget) => Compact(widget)
        ? "Подпись скрыта автоматически при размере 1×1" : "Показывать название";
}
