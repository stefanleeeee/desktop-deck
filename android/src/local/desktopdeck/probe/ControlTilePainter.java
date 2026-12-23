package local.desktopdeck.probe;

import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;

final class ControlTilePainter {
    static void draw(Tile tile, Canvas canvas, float width, float height, int white, int gray) {
        float size = ActionButtonLayout.iconSize(tile.type, width, height);
        float x = width / 2;
        float y = height * ActionButtonLayout.centerFraction(tile.type, tile.cw, tile.rh, tile.showLabel);
        tile.p.setColor(Color.rgb(40, 40, 40));
        canvas.drawCircle(x, y, size / 2 + 2, tile.p);
        String key = PowerContract.MUTE.equals(tile.type) ? "muted" : "micMuted";
        boolean muted = (PowerContract.MUTE.equals(tile.type) || PowerContract.MICROPHONE.equals(tile.type)) && tile.fresh() && tile.control.values.optBoolean(key);
        ControlIconPainter.draw(tile, canvas, x, y, size * .65f, muted);
        if (!ActionButtonLayout.compact(tile.type, tile.cw, tile.rh)) {
            if (tile.showLabel) {
                tile.text(canvas, tile.label, x, height * .68f, 17, white, Paint.Align.CENTER);
            }
            if ((PowerContract.MUTE.equals(tile.type) || PowerContract.MICROPHONE.equals(tile.type))) {
                String status = !tile.fresh() || tile.control.values.isNull(key) ? "N/A" : muted ? "MUTED" : "ON";
                tile.text(canvas, status, x, height * .87f, 16, gray, Paint.Align.CENTER);
            }
        }
    }
    private ControlTilePainter() {
    }
}
