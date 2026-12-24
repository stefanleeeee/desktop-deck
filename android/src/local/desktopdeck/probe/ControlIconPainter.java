package local.desktopdeck.probe;

import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.Color;

final class ControlIconPainter {
    static void draw(Tile tile, Canvas canvas, float x, float y, float size, boolean muted) {
        int saved = canvas.save();
        canvas.translate(x, y);
        canvas.scale(size / 32, size / 32);
        tile.p.setStyle(Paint.Style.STROKE);
        tile.p.setStrokeWidth(2);
        tile.p.setStrokeCap(Paint.Cap.ROUND);
        tile.p.setStrokeJoin(Paint.Join.ROUND);
        tile.p.setColor(tile.accent);
        drawShape(tile, canvas);
        if (muted) {
            tile.p.setColor(Color.rgb(248, 113, 113));
            tile.p.setStrokeWidth(2.5f);
            canvas.drawLine(-13, 13, 13, -13, tile.p);
        }
        tile.p.setStyle(Paint.Style.FILL);
        canvas.restoreToCount(saved);
    }
    private static void drawShape(Tile tile, Canvas canvas) {
        if (PowerContract.MUTE.equals(tile.type)) {
            tile.rect.set(-11, -12, 11, 12);
            canvas.drawArc(tile.rect, 180, 180, false, tile.p);
            tile.rect.set(-13, -1, -7, 12);
            canvas.drawRoundRect(tile.rect, 3, 3, tile.p);
            tile.rect.set(7, -1, 13, 12);
            canvas.drawRoundRect(tile.rect, 3, 3, tile.p);
        } else if (PowerContract.MICROPHONE.equals(tile.type)) {
            tile.rect.set(-5, -13, 5, 7);
            canvas.drawRoundRect(tile.rect, 5, 5, tile.p);
            tile.rect.set(-10, -9, 10, 11);
            canvas.drawArc(tile.rect, 0, 180, false, tile.p);
            canvas.drawLine(0, 11, 0, 15, tile.p);
            canvas.drawLine(-5, 15, 5, 15, tile.p);
        } else if (PowerContract.SCREENSHOT.equals(tile.type)) {
            canvas.drawRect(-14, -10, 14, 10, tile.p);
            canvas.drawCircle(0, 0, 6, tile.p);
        } else if (PowerContract.LOCK.equals(tile.type)) {
            tile.rect.set(-7, -15, 7, 7);
            canvas.drawArc(tile.rect, 180, 180, false, tile.p);
            canvas.drawRect(-11, -4, 11, 14, tile.p);
        } else if (PowerContract.RESTART.equals(tile.type)) {
            tile.rect.set(-12, -12, 12, 12);
            canvas.drawArc(tile.rect, -70, 290, false, tile.p);
            canvas.drawLine(5, -15, 11, -10, tile.p);
            canvas.drawLine(11, -10, 5, -6, tile.p);
        } else if (PowerContract.SHUTDOWN.equals(tile.type)) {
            tile.rect.set(-12, -12, 12, 12);
            canvas.drawArc(tile.rect, -55, 290, false, tile.p);
            canvas.drawLine(0, -15, 0, -2, tile.p);
        } else {
            Path moon = new Path();
            tile.rect.set(-13, -13, 13, 13);
            moon.addArc(tile.rect, -67.38f, -225.24f);
            tile.rect.set(-3, -13, 23, 13);
            moon.arcTo(tile.rect, 112.62f, 134.76f);
            moon.close();
            moon.computeBounds(tile.rect, true);
            moon.offset(-tile.rect.centerX(), -tile.rect.centerY());
            canvas.drawPath(moon, tile.p);
        }
    }
    private ControlIconPainter() {
    }
}
