using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace Shop_Application.Services.Recommendation
{
    public static class ImageFeatureExtractor
    {
        public static ImageFeatures Extract(Stream imageStream)
        {
            imageStream.Position = 0;

            using var img = Image.Load<Rgba32>(imageStream);

            img.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(96, 96),
                Mode = ResizeMode.Max
            }));

            // 3-stage: strict ignore white -> relaxed -> no ignore
            var p1 = Accumulate(img, ignoreNearWhite: true, brightThr: 0.92f, satThr: 0.10f);
            if (p1.count >= 50) return Build(p1);

            var p2 = Accumulate(img, ignoreNearWhite: true, brightThr: 0.97f, satThr: 0.07f);
            if (p2.count >= 50) return Build(p2);

            var p3 = Accumulate(img, ignoreNearWhite: false, brightThr: 0f, satThr: 0f);
            return Build(p3);
        }

        private static (double rSum, double gSum, double bSum, double b2Sum, double satSum, double hueX, double hueY, int count)
            Accumulate(Image<Rgba32> img, bool ignoreNearWhite, float brightThr, float satThr)
        {
            double rSum = 0, gSum = 0, bSum = 0;
            double b2Sum = 0;
            double satSum = 0;
            double hueX = 0, hueY = 0;
            int count = 0;

            img.ProcessPixelRows(accessor =>
            {
                for (int y = 0; y < accessor.Height; y++)
                {
                    var row = accessor.GetRowSpan(y);

                    for (int x = 0; x < row.Length; x++)
                    {
                        var p = row[x];

                        var rr = p.R / 255.0;
                        var gg = p.G / 255.0;
                        var bb = p.B / 255.0;

                        var max = Math.Max(rr, Math.Max(gg, bb));
                        var min = Math.Min(rr, Math.Min(gg, bb));
                        var brightness = (rr + gg + bb) / 3.0;
                        var saturation = max <= 0.0001 ? 0 : (max - min) / max;

                        if (ignoreNearWhite)
                        {
                            if (brightness > brightThr && saturation < satThr)
                                continue;
                        }

                        rSum += rr;
                        gSum += gg;
                        bSum += bb;

                        b2Sum += brightness * brightness;

                        // Hue (only meaningful if saturation is not tiny)
                        if (saturation > 0.05)
                        {
                            var hue = RgbToHueRadians(rr, gg, bb);
                            // weight by saturation => low-sat pixels affect hue less
                            hueX += Math.Cos(hue) * saturation;
                            hueY += Math.Sin(hue) * saturation;
                            satSum += saturation;
                        }

                        count++;
                    }
                }
            });

            return (rSum, gSum, bSum, b2Sum, satSum, hueX, hueY, count);
        }

        private static ImageFeatures Build((double rSum, double gSum, double bSum, double b2Sum, double satSum, double hueX, double hueY, int count) p)
        {
            var count = Math.Max(1, p.count);

            var r = (float)(p.rSum / count);
            var g = (float)(p.gSum / count);
            var b = (float)(p.bSum / count);

            var brightness = (r + g + b) / 3f;

            var max = Math.Max(r, Math.Max(g, b));
            var min = Math.Min(r, Math.Min(g, b));
            var saturation = max <= 0.0001f ? 0f : (max - min) / max;

            var meanB = (float)((p.rSum / count + p.gSum / count + p.bSum / count) / 3.0);
            var meanB2 = (float)(p.b2Sum / count);
            var variance = Math.Max(0f, meanB2 - meanB * meanB);
            var contrast = (float)Math.Sqrt(variance);

            float hx = 0, hy = 0;
            if (p.satSum > 0.0001)
            {
                hx = (float)(p.hueX / p.satSum);
                hy = (float)(p.hueY / p.satSum);
            }

            return new ImageFeatures
            {
                R = r,
                G = g,
                B = b,
                Brightness = brightness,
                Saturation = saturation,
                Warmth = r - b,
                HueX = hx,
                HueY = hy,
                Contrast = contrast
            };
        }

        private static double RgbToHueRadians(double r, double g, double b)
        {
            // Standard HSV hue calculation (0..2PI)
            var max = Math.Max(r, Math.Max(g, b));
            var min = Math.Min(r, Math.Min(g, b));
            var delta = max - min;

            if (delta < 1e-8) return 0;

            double h;
            if (Math.Abs(max - r) < 1e-8)
                h = ((g - b) / delta) % 6.0;
            else if (Math.Abs(max - g) < 1e-8)
                h = ((b - r) / delta) + 2.0;
            else
                h = ((r - g) / delta) + 4.0;

            h *= (Math.PI / 3.0); // 60deg => PI/3
            if (h < 0) h += 2.0 * Math.PI;
            return h;
        }
    }
}
