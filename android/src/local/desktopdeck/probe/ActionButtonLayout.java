package local.desktopdeck.probe;

/** Pure layout policy; keep in sync with Windows ActionButtonLayout.cs. */
final class ActionButtonLayout {
    static final String TYPE = "action_button";
    static final int COMPACT_MINIMUM = 24;

    static boolean supported(String type) {
        return TYPE.equals(type) || PowerContract.isControl(type);
    }
    static boolean compact(String type, int columns, int rows) {
        return supported(type) && columns == 1 && rows == 1;
    }
    static boolean showLabel(String type, int columns, int rows, boolean requested) {
        return requested && !compact(type, columns, rows);
    }
    static float centerFraction(String type, int columns, int rows, boolean requested) {
        return supported(type) && !showLabel(type, columns, rows, requested) ? .5f : .36f;
    }
    static float iconSize(String type, float width, float height) {
        return supported(type) ? Math.max(8, Math.min(48, Math.min(width, height) - 12)) : 48;
    }
    private ActionButtonLayout() {
    }
}
