using Microsoft.AspNetCore.Http;
using Shop_Application.Interfaces;
using Shop_Application.Services.Recommendation;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System.Collections.Concurrent;

namespace Shop_Application.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly IProductRepository _productRepository;

        // Simple in-memory cache for product image features
        private static readonly ConcurrentDictionary<string, ImageFeatures> _featureCache = new();

        public RecommendationService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<CeilingRecommendationViewModel> RecommendLustersAsync(IFormFile ceilingPhoto, int topN, CancellationToken ct)
        {
            var vm = new CeilingRecommendationViewModel();

            if (ceilingPhoto == null || ceilingPhoto.Length == 0)
            {
                vm.Message = "لطفاً یک عکس انتخاب کنید.";
                return vm;
            }

            if (ceilingPhoto.Length > 5 * 1024 * 1024)
            {
                vm.Message = "حجم عکس زیاد است (حداکثر 5MB).";
                return vm;
            }

            var allowed = new[] { "image/jpeg", "image/png", "image/webp" };
            if (!allowed.Contains(ceilingPhoto.ContentType))
            {
                vm.Message = "فرمت فایل معتبر نیست. JPG/PNG/WEBP مجاز است.";
                return vm;
            }

            byte[] bytes;
            await using (var ms = new MemoryStream())
            {
                await ceilingPhoto.CopyToAsync(ms, ct);
                bytes = ms.ToArray();
            }

            vm.UploadedImageDataUrl = $"data:{ceilingPhoto.ContentType};base64,{Convert.ToBase64String(bytes)}";

            ImageFeatures room;
            await using (var roomStream = new MemoryStream(bytes))
            {
                room = ImageFeatureExtractor.Extract(roomStream);
            }

            vm.Brightness = room.Brightness;
            vm.Tone = room.Warmth > 0.06f ? "گرم" : room.Warmth < -0.06f ? "سرد" : "خنثی";

            var products = await _productRepository.GetAllForViwe();

            // Score products by similarity to room photo
            var scored = new List<(ProductViewModel product, double score)>();

            foreach (var p in products)
            {
                var pic = p.Pictures?
                    .OrderBy(x => x.PositionId)
                    .FirstOrDefault();

                if (pic == null || string.IsNullOrWhiteSpace(pic.Name))
                    continue;

                // Product images are served from: ~/ProductImag/{Name}
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ProductImag", pic.Name);

                if (!File.Exists(imagePath))
                    continue;

                ImageFeatures prodFeatures;
                if (!_featureCache.TryGetValue(imagePath, out prodFeatures))
                {
                    await using var fs = File.OpenRead(imagePath);
                    prodFeatures = ImageFeatureExtractor.Extract(fs);
                    _featureCache[imagePath] = prodFeatures;
                }

                var score = Distance(room, prodFeatures);
                score = ApplyNameHeuristic(vm.Tone, p.ProductName, score);

                scored.Add((p, score));
            }

            var top = scored
    .OrderBy(x => x.score)
    .Take(Math.Max(1, topN))
    .ToList();

            vm.Products = top.Select(x => x.product).ToList();

            // ProductViewModel تو پروژه شما ProductId داره
            vm.Scores = top.ToDictionary(x => x.product.ProductId, x => x.score);


            if (vm.Products.Count == 0)
            {
                vm.Message = "نتوانستم پیشنهاد بسازم. احتمالاً تصاویر محصولات داخل wwwroot/ProductImag موجود نیست یا نام فایل‌ها با دیتابیس نمی‌خواند.";
            }

            return vm;
        }



        private static double Distance(ImageFeatures room, ImageFeatures prod)
        {
            var dr = room.R - prod.R;
            var dg = room.G - prod.G;
            var db = room.B - prod.B;

            var colorDist = Math.Sqrt(dr * dr + dg * dg + db * db);

            // Hue vector distance (0..~2)
            var dhx = room.HueX - prod.HueX;
            var dhy = room.HueY - prod.HueY;
            var hueDist = Math.Sqrt(dhx * dhx + dhy * dhy);

            var warmthDist = Math.Abs(room.Warmth - prod.Warmth);
            var brightnessDist = Math.Abs(room.Brightness - prod.Brightness);
            var contrastDist = Math.Abs(room.Contrast - prod.Contrast);

            // weights (simple & قابل تنظیم)
            return (colorDist * 0.45)
                 + (hueDist * 0.25)
                 + (warmthDist * 0.15)
                 + (brightnessDist * 0.10)
                 + (contrastDist * 0.05);
        }

        private static double ApplyNameHeuristic(string? toneFa, string productName, double score)
        {
            if (string.IsNullOrWhiteSpace(productName) || string.IsNullOrWhiteSpace(toneFa))
                return score;

            var name = productName.Trim();

            bool isGold = name.Contains("طلایی") || name.Contains("گلد") || name.Contains("برنز") || name.Contains("مسی");
            bool isSilver = name.Contains("نقره") || name.Contains("سیلور") || name.Contains("کروم") || name.Contains("استیل");
            bool isBlack = name.Contains("مشکی") || name.Contains("بلک");
            bool isWhite = name.Contains("سفید") || name.Contains("وایت");

            // اگر سقف گرم بود: طلایی/برنز بهتر
            if (toneFa == "گرم")
            {
                if (isGold) return score * 0.85;
                if (isSilver) return score * 1.08;
            }

            // اگر سقف سرد بود: سیلور/کروم بهتر
            if (toneFa == "سرد")
            {
                if (isSilver) return score * 0.85;
                if (isGold) return score * 1.08;
            }

            // خنثی: کمی ترجیح به مشکی/سفید (معمولاً مدرن‌تر)
            if (toneFa == "خنثی")
            {
                if (isBlack || isWhite) return score * 0.93;
            }

            return score;
        }


    }
}
