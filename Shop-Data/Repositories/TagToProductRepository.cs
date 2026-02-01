using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Product;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class TagToProductRepository : CrudRepository<TagToProduct> , ITagToProductRepository
    {
        public TagToProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task DeleteProductTags(int productId)
        {
            var tags = await _context.TagToProducts.Where(c=> c.ProductId == productId).ToListAsync();
            _context.TagToProducts.RemoveRange(tags);
            await SaveChangesAsync();
        }

        public async Task<List<ProductViewModel>> GetProductsBySearch(string search)
        {
            return await _context.TagToProducts
                .Where(c => c.Tag.Name.Contains(search))
                .Include(c => c.Product)
                .Include(c => c.Product.CategoryToProducts)
                .Select(x => new ProductViewModel()
                {
                    CreatedTime = x.Product.CreatedTime,
                    Discount = x.Product.Discount,
                    PageTitle = x.Product.PageTitle,
                    Pictures = x.Product.Pictures,
                    ProductId = x.Product.ProductId,
                    Price = x.Product.Price,
                    ProductName = x.Product.ProductName,
                    QuantityInStock = x.Product.QuantityInStock,
                    CategoryName = x.Product.CategoryToProducts.Where(c => c.ProductId == x.Product.ProductId).Select(c => c.Category.Name).FirstOrDefault()
                })
                .ToListAsync();
        }
    }
}
