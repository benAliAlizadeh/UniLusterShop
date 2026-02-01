using Shop_Domain.Entities.Product;
using Shop_Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces.Admin
{
    public interface IAdminProductSevice
    {
        Task<AdminProductViewModel> GetProduct(int id);
        Task<IEnumerable<Product>> GetProducts();
        Task EditProduct(AdminProductViewModel model);
    }
}
