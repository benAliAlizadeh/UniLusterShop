using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Product;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using Shop_Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class ProductRepository : CrudRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<ProductViewModel>> GetAllForViwe() => await _context.Products
                .Where(c => c.IsActive)
                .Include(c => c.Pictures)
                .Include(c => c.CategoryToProducts)
                .Select(x => new ProductViewModel
                {
                    CreatedTime = x.CreatedTime,
                    Discount = x.Discount,
                    PageTitle = x.PageTitle,
                    Pictures = x.Pictures.Take(2).ToList(),
                    ProductId = x.ProductId,
                    Price = x.Price,
                    ProductName = x.ProductName,
                    QuantityInStock = x.QuantityInStock,
                    CategoryName = x.CategoryToProducts.Where(c => c.ProductId == x.ProductId).Select(c => c.Category.Name).FirstOrDefault()
                })
                .ToListAsync();

        public async Task<Product> GetProduct(int id) => await _context.Products
            .Where(c => c.ProductId == id)
            .Include(c => c.Pictures)
            .Include(c => c.ProductFeatures)
            .Include(c => c.Comments)
            .Include(c => c.Properteis)
            .Include(c => c.Seller)
            .Include(c => c.CategoryToProducts).ThenInclude(c => c.Category)
            .Include(c => c.TagToProducts).ThenInclude(c => c.Tag)
            .SingleOrDefaultAsync();

        public async Task<Product> GetProductById(int id) => await _context.Products
                .Where(c => c.ProductId == id && c.IsActive)
                .Include(c => c.Pictures)
                .Include(c => c.ProductFeatures)
                .Include(c => c.Comments).ThenInclude(f => f.User)
                .Include(c => c.Properteis)
                .Include(c => c.CategoryToProducts).ThenInclude(f => f.Category)
                .Include(c => c.TagToProducts).ThenInclude(f => f.Tag)
                .SingleOrDefaultAsync();

        public async Task<List<ProductViewModel>> GetProducts(int pageId = 1) => await _context.Products
                .Where(c => c.IsActive)
                .Include(c => c.Pictures)
                .Include(c => c.CategoryToProducts)
                .Select(x => new ProductViewModel
                {
                    CreatedTime = x.CreatedTime,
                    Discount = x.Discount,
                    PageTitle = x.PageTitle,
                    Pictures = x.Pictures.Take(2).ToList(),
                    ProductId = x.ProductId,
                    Price = x.Price,
                    ProductName = x.ProductName,
                    QuantityInStock = x.QuantityInStock,
                    CategoryName = x.CategoryToProducts.Where(c => c.ProductId == x.ProductId).Select(c => c.Category.Name).FirstOrDefault()
                })
                .Skip((pageId - 1) * 30).Take(30)
                .OrderByDescending(c => c.CreatedTime)
                .ToListAsync();

        public async Task<IEnumerable<Product>> GetProducts() => await _context.Products
            .Include(c => c.Pictures)
            .OrderByDescending(c => c.IsActive)
            .ToListAsync();

        public async Task<List<ProductViewModel>> GetProductsBySearch(string search) => await _context.Products
                .Where(c => c.IsActive && (
                c.PageTitle.Contains(search) ||
                c.Description.Contains(search) ||
                c.ProductName.Contains(search) ||
                c.Made.Contains(search) ||
                c.ShortDescription.Contains(search)))
                .Include(c => c.Pictures)
                .Include(c => c.CategoryToProducts)
                .Select(x => new ProductViewModel
                {
                    CreatedTime = x.CreatedTime,
                    Discount = x.Discount,
                    PageTitle = x.PageTitle,
                    Pictures = x.Pictures.Take(2).ToList(),
                    ProductId = x.ProductId,
                    Price = x.Price,
                    ProductName = x.ProductName,
                    QuantityInStock = x.QuantityInStock,
                    CategoryName = x.CategoryToProducts.Where(c => c.ProductId == x.ProductId).Select(c => c.Category.Name).FirstOrDefault()
                })
                .ToListAsync();

        public async Task<List<ProductViewModel>> GetProductsBySeller(int sellerId) => await _context.Products
               .Where(c => c.IsActive && c.SellerId == sellerId)
               .Include(c => c.Pictures)
               .Include(c => c.CategoryToProducts)
               .Select(x => new ProductViewModel
               {
                   CreatedTime = x.CreatedTime,
                   Discount = x.Discount,
                   PageTitle = x.PageTitle,
                   Pictures = x.Pictures.Take(2).ToList(),
                   ProductId = x.ProductId,
                   Price = x.Price,
                   ProductName = x.ProductName,
                   QuantityInStock = x.QuantityInStock,
                   CategoryName = x.CategoryToProducts.Where(c => c.ProductId == x.ProductId).Select(c => c.Category.Name).FirstOrDefault()
               })
               .ToListAsync();

        public async Task<int> GetProductsCount() => await _context.Products.CountAsync(c => c.IsActive);

        public async Task<List<ProductViewModel>> GetRelatedProducts(int id)
        {
            List<ProductViewModel> products = new List<ProductViewModel>();

            var tags = await _context.TagToProducts
                .Where(c => c.ProductId == id)
                .ToListAsync();
            var cats = await _context.CategoryToProducts
               .Where(c => c.ProductId == id)
               .ToListAsync();

            foreach (var item in tags)
            {
                var pro = await _context.TagToProducts
                    .Where(c => c.TagId == item.TagId)
                    .Include(c => c.Product).ThenInclude(c => c.Pictures)
                    .Include(c => c.Product.CategoryToProducts)
                    .Include(c => c.Tag)
                    .Select(x => new ProductViewModel
                    {
                        CreatedTime = x.Product.CreatedTime,
                        Discount = x.Product.Discount,
                        PageTitle = x.Product.PageTitle,
                        Pictures = x.Product.Pictures.Take(1).ToList(),
                        ProductId = x.ProductId,
                        Price = x.Product.Price,
                        ProductName = x.Product.ProductName,
                        QuantityInStock = x.Product.QuantityInStock,
                        CategoryName = x.Product.CategoryToProducts.Where(c => c.ProductId == x.ProductId).Select(c => c.Category.Name).FirstOrDefault(),
                        IsActive = x.Product.IsActive
                    })
                    .Where(c => c.IsActive)
                    .ToListAsync();

                products.AddRange(pro);
            }

            foreach (var item in cats)
            {
                var pro = await _context.CategoryToProducts
                    .Where(c => c.CategoryId == item.CategoryId)
                    .Include(c => c.Product).ThenInclude(c => c.Pictures)
                    .Include(c => c.Product.CategoryToProducts)
                    .Select(x => new ProductViewModel
                    {
                        CreatedTime = x.Product.CreatedTime,
                        Discount = x.Product.Discount,
                        PageTitle = x.Product.PageTitle,
                        Pictures = x.Product.Pictures.Take(1).ToList(),
                        ProductId = x.Product.ProductId,
                        Price = x.Product.Price,
                        ProductName = x.Product.ProductName,
                        QuantityInStock = x.Product.QuantityInStock,
                        CategoryName = x.Product.CategoryToProducts.Where(c => c.ProductId == x.ProductId).Select(c => c.Category.Name).FirstOrDefault(),
                        IsActive = x.Product.IsActive
                    })
                    .Where(c => c.IsActive)
                    .ToListAsync();

                products.AddRange(pro);
            }

            products.Distinct().ToList();
            products.Take(10).OrderByDescending(x => x.CreatedTime).ToList();

            return products;
        }
    }
}
