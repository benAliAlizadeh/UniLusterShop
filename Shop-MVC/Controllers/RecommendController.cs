using Microsoft.AspNetCore.Mvc;
using Shop_Application.Interfaces;
using Shop_Domain.ViewModels;

namespace Shop_MVC.Controllers
{
    public class RecommendController : Controller
    {
        private readonly IRecommendationService _recommendation;

        public RecommendController(IRecommendationService recommendation)
        {
            _recommendation = recommendation;
        }

        [HttpGet]
        [Route("/Recommend")]
        public IActionResult Index()
        {
            return View(new CeilingRecommendationViewModel());
        }

        [HttpPost]
        [Route("/Recommend")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(IFormFile ceilingPhoto, CancellationToken ct)
        {
            var model = await _recommendation.RecommendLustersAsync(ceilingPhoto, topN: 3, ct);
            return View(model);
        }
    }
}
