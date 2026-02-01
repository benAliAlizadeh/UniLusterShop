using Shop_Domain.Entities.Product;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface ITagToProductRepository : ICrudRepository<TagToProduct>
    {
        Task<List<ProductViewModel>> GetProductsBySearch(string search);
        Task DeleteProductTags(int productId);
    }
}
