namespace Shop_Application.Services.Recommendation
{
    public sealed class ImageFeatures
    {
        public float R { get; set; }
        public float G { get; set; }
        public float B { get; set; }

        public float Brightness { get; set; }
        public float Saturation { get; set; }
        public float Warmth { get; set; }   // R - B

        // Hue vector (cos/sin) weighted by saturation
        public float HueX { get; set; }
        public float HueY { get; set; }

        // Brightness std-dev (simple contrast)
        public float Contrast { get; set; }
    }
}
