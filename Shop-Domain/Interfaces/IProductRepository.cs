using Shop_Domain.Entities.Product;
using Shop_Domain.ViewModels;
using Shop_Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IProductRepository : ICrudRepository<Product>
    {
        Task<List<ProductViewModel>> GetAllForViwe();
        Task<List<ProductViewModel>> GetProducts(int pageId = 1);
        Task<List<ProductViewModel>> GetProductsBySearch(string search);

        Task<List<ProductViewModel>> GetProductsBySeller(int sellerId);
        Task<List<ProductViewModel>> GetRelatedProducts(int id);
        Task<int> GetProductsCount();
        Task<Product> GetProductById(int id);

        Task<IEnumerable<Product>> GetProducts();
        Task<Product> GetProduct(int id);
    }
}
