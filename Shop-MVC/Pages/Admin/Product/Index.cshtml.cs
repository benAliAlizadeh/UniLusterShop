using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Product;
using Shop_Domain.ViewModels;

namespace Shop_MVC.Pages.Admin
{
    public class ProductsModel : PageModel
    {
        private readonly IAdminProductSevice _product;
        public ProductsModel(IAdminProductSevice product)
        {
            _product = product;
        }

        public IEnumerable<Product> Products { get; set; }
        public async Task OnGetAsync()
        {
            Products = await _product.GetProducts();
        }
    }
}
