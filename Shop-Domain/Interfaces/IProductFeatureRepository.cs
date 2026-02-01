using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IProductFeatureRepository : ICrudRepository<ProductFeature>
    {
        Task<List<ProductFeature>> GetFeaturesAsync(int productId);
        Task<ProductFeature> GetFeatureAsync(int productId, string value);
    }
}
