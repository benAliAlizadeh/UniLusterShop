using Microsoft.AspNetCore.Http;
using Shop_Domain.ViewModels;
using System.Threading;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface IRecommendationService
    {
        Task<CeilingRecommendationViewModel> RecommendLustersAsync(IFormFile ceilingPhoto, int topN, CancellationToken ct);
    }
}
