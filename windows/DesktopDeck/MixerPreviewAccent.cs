namespace DesktopDeck;

internal static class MixerPreviewAccent {
    public static Color Read(Bitmap image, Color fallback) {
        var bins = new double[24];
        for (int y = 0; y < image.Height; y += 2) {
            for (int x = 0; x < image.Width; x += 2) {
                var pixel = image.GetPixel(x, y);
                if (pixel.A >= 128 && pixel.GetSaturation() >= .25f && Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) >= 51) {
                    bins[Math.Min(23, (int)(pixel.GetHue() / 15))] += pixel.GetSaturation();
                }
            }
        }
        int best = -1;
        double weight = 0;
        for (int bin = 0; bin < bins.Length; bin++) {
            double value = bins[bin] + bins[(bin + 1) % 24] + bins[(bin + 23) % 24];
            if (value > weight) {
                weight = value;
                best = bin;
            }
        }
        if (best < 0) {
            return fallback;
        }
        float hue = best * 15 + 7.5f;
        float sector = hue / 60;
        int cross = (int)(255 * (1 - Math.Abs(sector % 2 - 1)));
        return (int)sector switch {
            0 => Color.FromArgb(255, cross, 0),
            1 => Color.FromArgb(cross, 255, 0),
            2 => Color.FromArgb(0, 255, cross),
            3 => Color.FromArgb(0, cross, 255),
            4 => Color.FromArgb(cross, 0, 255),
            _ => Color.FromArgb(255, 0, cross)
        };
    }
}
