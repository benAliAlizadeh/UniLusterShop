using Shop_Domain.Entities.Product;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface ICategoryToProductRepository : ICrudRepository<CategoryToProduct>
    {
        Task<List<ProductViewModel>> GetProductsBySearch(string search);
        Task<List<ProductViewModel>> GetProductsByCategory(int categoryId, string category);
        Task DeleteProductCats(int productId);
    }
}
