using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface ICategoryRepository : ICrudRepository<Category>
    {
        Task<List<Category>> GetParentCategoreis();
        Task<List<Category>> GetChildCategoreis();
    }
}
