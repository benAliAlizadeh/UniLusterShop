using Shop_Domain.Entities.Seller;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface ISellerService
    {
        Task SellerRegister(SelerViewModel model);
        Task<Seller> GetSeller();
        Task<EditProductViewModel> GetEditProduct(int id);

        Task CreateProduct(CreateProductViewModel model, string[]? color);
        Task EditProduct(EditProductViewModel model);
    }
}
