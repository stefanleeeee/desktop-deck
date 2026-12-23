using System.Drawing.Drawing2D;

namespace DesktopDeck;

internal enum EditorSymbol { None, Layers, Undo, Redo, Settings, Plus, Tablet, Chip, Disks, Tasks, Mixer, Music, Apps, Chevron, Copy, Trash, Grid, Folder, Volume, Mic, Power, Moon, Search, Lock, Home, ArrowLeft, ArrowRight, Save, Palette }

internal static class EditorGlyph {
    public static EditorSymbol ForWidget(string type) => type switch {
        "system_monitor" or "cpu_monitor" or "gpu_monitor" or "ram_monitor" => EditorSymbol.Chip,
        "disk_usage" => EditorSymbol.Disks,
        "notes" or "checklist" => EditorSymbol.Tasks,
        "audio_mixer" or "application_volume" => EditorSymbol.Mixer,
        "media_controls" => EditorSymbol.Music,
        "master_volume" or "mute" => EditorSymbol.Volume,
        "microphone" => EditorSymbol.Mic,
        PowerContract.Screenshot => EditorSymbol.Tablet, PowerContract.Restart => EditorSymbol.Redo, PowerContract.Lock => EditorSymbol.Lock,
        "shutdown" => EditorSymbol.Power,
        "sleep" => EditorSymbol.Moon,
        _ => EditorSymbol.Apps
    };
    public static void Draw(Graphics graphics, EditorSymbol symbol, RectangleF box, Color color) {
        var saved = graphics.Save();
        try {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TranslateTransform(box.X, box.Y);
            graphics.ScaleTransform(box.Width / 24, box.Height / 24);
            using var pen = new Pen(color, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            Shape(graphics, pen, symbol);
        } finally {
            graphics.Restore(saved);
        }
    }
    static void Shape(Graphics g, Pen p, EditorSymbol symbol) {
        switch (symbol) {
            case EditorSymbol.Lock:
                g.DrawRectangle(p, 4, 10, 16, 12);
                g.DrawArc(p, 7, 1, 10, 16, 180, 180);
                break;
            case EditorSymbol.Home:
                g.DrawLines(p, new PointF[] { new(2, 11), new(12, 2), new(22, 11) });
                g.DrawLines(p, new PointF[] { new(5, 9), new(5, 22), new(19, 22), new(19, 9) });
                g.DrawRectangle(p, 10, 15, 4, 7);
                break;
            case EditorSymbol.ArrowLeft:
            case EditorSymbol.ArrowRight:
                if (symbol == EditorSymbol.ArrowRight) {
                    g.TranslateTransform(24, 0);
                    g.ScaleTransform(-1, 1);
                }
                g.DrawLine(p, 3, 12, 21, 12);
                g.DrawLines(p, new PointF[] { new(10, 5), new(3, 12), new(10, 19) });
                break;
            case EditorSymbol.Save:
                g.DrawRectangle(p, 3, 3, 18, 18);
                g.DrawRectangle(p, 7, 3, 10, 6);
                g.DrawRectangle(p, 7, 14, 10, 7);
                break;
            case EditorSymbol.Palette:
                g.DrawEllipse(p, 2, 2, 20, 20);
                g.DrawEllipse(p, 6, 7, 2, 2);
                g.DrawEllipse(p, 12, 5, 2, 2);
                g.DrawEllipse(p, 16, 10, 2, 2);
                g.DrawEllipse(p, 7, 14, 2, 2);
                break;
            case EditorSymbol.Layers:
                g.DrawPolygon(p, new PointF[] { new(12, 2), new(22, 7), new(12, 12), new(2, 7) });
                g.DrawLines(p, new PointF[] { new(2, 12), new(12, 17), new(22, 12) });
                g.DrawLines(p, new PointF[] { new(2, 17), new(12, 22), new(22, 17) });
                break;
            case EditorSymbol.Undo:
            case EditorSymbol.Redo:
                if (symbol == EditorSymbol.Redo) {
                    g.TranslateTransform(24, 0);
                    g.ScaleTransform(-1, 1);
                }
                g.DrawLines(p, new PointF[] { new(8, 4), new(3, 9), new(8, 14) });
                g.DrawArc(p, 3, 8, 17, 12, 220, 270);
                break;
            case EditorSymbol.Plus:
                g.DrawLine(p, 5, 12, 19, 12);
                g.DrawLine(p, 12, 5, 12, 19);
                break;
            case EditorSymbol.Chevron:
                g.DrawLines(p, new PointF[] { new(9, 5), new(16, 12), new(9, 19) });
                break;
            case EditorSymbol.Chip:
                g.DrawRectangle(p, 6, 6, 12, 12);
                g.DrawRectangle(p, 9, 9, 6, 6);
                for (int n = 8; n <= 16; n += 4) {
                    g.DrawLine(p, n, 2, n, 6);
                    g.DrawLine(p, n, 18, n, 22);
                    g.DrawLine(p, 2, n, 6, n);
                    g.DrawLine(p, 18, n, 22, n);
                }
                break;
            case EditorSymbol.Tasks:
                g.DrawLines(p, new PointF[] { new(4, 12), new(9, 17), new(21, 4) });
                g.DrawLines(p, new PointF[] { new(21, 12), new(21, 21), new(3, 21), new(3, 3), new(14, 3) });
                break;
            case EditorSymbol.Mixer:
                for (int n = 5; n <= 19; n += 7) {
                    int x = n == 12 ? 16 : 8;
                    g.DrawLine(p, 2, n, x - 3, n);
                    g.DrawLine(p, x + 3, n, 22, n);
                    g.DrawEllipse(p, x - 3, n - 3, 6, 6);
                }
                break;
            case EditorSymbol.Music:
                g.DrawLines(p, new PointF[] { new(10, 18), new(10, 4), new(21, 2), new(21, 16) });
                g.DrawEllipse(p, 3, 16, 7, 5);
                g.DrawEllipse(p, 14, 14, 7, 5);
                break;
            case EditorSymbol.Disks:
                g.DrawPolygon(p, new PointF[] { new(5, 4), new(19, 4), new(22, 13), new(2, 13) });
                g.DrawRectangle(p, 2, 13, 20, 7);
                g.DrawLine(p, 6, 16, 9, 16);
                break;
            case EditorSymbol.Tablet:
                g.DrawRectangle(p, 2, 4, 20, 16);
                g.DrawEllipse(p, 18, 11, 1, 1);
                break;
            case EditorSymbol.Search:
                g.DrawEllipse(p, 3, 3, 12, 12);
                g.DrawLine(p, 14, 14, 21, 21);
                break;
            case EditorSymbol.Copy:
                g.DrawRectangle(p, 3, 3, 13, 15);
                g.DrawLines(p, new PointF[] { new(18, 7), new(22, 7), new(22, 22), new(9, 22), new(9, 20) });
                break;
            case EditorSymbol.Trash:
                g.DrawLine(p, 3, 6, 21, 6);
                g.DrawRectangle(p, 8, 3, 8, 3);
                g.DrawLines(p, new PointF[] { new(5, 6), new(6, 21), new(18, 21), new(19, 6) });
                g.DrawLine(p, 10, 10, 10, 17);
                g.DrawLine(p, 14, 10, 14, 17);
                break;
            case EditorSymbol.Power:
            case EditorSymbol.Moon:
            case EditorSymbol.Volume:
            case EditorSymbol.Mic:
                string type = symbol switch {
                    EditorSymbol.Power => PowerContract.Shutdown, EditorSymbol.Moon => PowerContract.Sleep,
                    EditorSymbol.Volume => PowerContract.Mute, _ => PowerContract.Microphone
                };
                ControlIconPainter.Draw(g, type, 12, 12, 20, p.Color, false);
                break;
            case EditorSymbol.Settings:
                g.DrawEllipse(p, 4, 4, 16, 16);
                g.DrawEllipse(p, 9, 9, 6, 6);
                for (int n = 0; n < 8; n++) {
                    double angle = n * Math.PI / 4;
                    g.DrawLine(p, 12 + 8 * (float)Math.Cos(angle), 12 + 8 * (float)Math.Sin(angle),
                        12 + 11 * (float)Math.Cos(angle), 12 + 11 * (float)Math.Sin(angle));
                }
                break;
            default:
                for (int row = 0; row < 2; row++) {
                    for (int col = 0; col < 2; col++) {
                        g.DrawRectangle(p, 3 + col * 11, 3 + row * 11, 7, 7);
                    }
                }
                break;
        }
    }
}
