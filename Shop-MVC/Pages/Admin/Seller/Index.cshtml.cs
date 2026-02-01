using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Data.Repositories;
using Shop_Domain.Entities.Seller;

namespace Shop_MVC.Pages.Admin.Seller
{
    public class IndexModel : PageModel
    {
        private readonly IAdminSellerService _service;
        public IndexModel(IAdminSellerService service)
        {
            _service= service;
        }

        public List<Shop_Domain.Entities.Seller.Seller> Sellers { get; set; }
        public async Task OnGetAsync()
        {
            Sellers = await _service.GetSellers();
        }
    }
}
