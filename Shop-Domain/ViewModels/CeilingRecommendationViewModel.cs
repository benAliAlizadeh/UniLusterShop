using System.Collections.Generic;

namespace Shop_Domain.ViewModels
{
    public class CeilingRecommendationViewModel
    {
        public string? UploadedImageDataUrl { get; set; }
        public string? Message { get; set; }

        public float Brightness { get; set; }
        public string? Tone { get; set; }

        public List<ProductViewModel> Products { get; set; } = new();

        public Dictionary<int, double> Scores { get; set; } = new();
    }
}
