package local.desktopdeck.probe;

import android.graphics.Color;

/** Mirrored by Windows MonitorColors.cs. */
final class MonitorColors {
    static int forType(String type) {
        if ("cpu_monitor".equals(type)) {
            return Color.rgb(217, 70, 239);
        }
        return "gpu_monitor".equals(type) ? Color.rgb(103, 232, 249) : Color.rgb(163, 230, 53);
    }
    private MonitorColors() { }
}
