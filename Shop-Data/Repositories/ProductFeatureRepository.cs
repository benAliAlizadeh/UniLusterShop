using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Product;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class ProductFeatureRepository : CrudRepository<ProductFeature>, IProductFeatureRepository
    {
        public ProductFeatureRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<ProductFeature> GetFeatureAsync(int productId, string value) => await _context.ProductFeatures.FirstOrDefaultAsync(c => c.ProductId == productId && c.Value == value);

        public async Task<List<ProductFeature>> GetFeaturesAsync(int productId) => await _context.ProductFeatures.Where(c => c.ProductId == productId).ToListAsync();
    }
}
