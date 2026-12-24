package local.desktopdeck.probe;

import android.graphics.Color;
import org.json.JSONObject;

/** Optional fields mirrored by Windows DeckColors.cs. */
final class DeckColors {
    static final String INDIVIDUAL_COLORS = "useIndividualColors";
    static final String MONITOR_PALETTE = "useMonitorPalette";
    static final String SCREEN_ACCENT = "accent";
    static final String DEFAULT_TAB_ACCENT = "#C084FC";
    static int tabAccent(JSONObject screen) {
        return Color.parseColor(screen.optString(SCREEN_ACCENT, DEFAULT_TAB_ACCENT));
    }
    static int tabBackground(int accent) {
        return Color.rgb((Color.red(accent) + 69) / 4,
                (Color.green(accent) + 69) / 4, (Color.blue(accent) + 69) / 4);
    }
    private DeckColors() { }
}
