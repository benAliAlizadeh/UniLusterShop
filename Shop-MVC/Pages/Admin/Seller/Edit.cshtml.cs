using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Seller;

namespace Shop_MVC.Pages.Admin.Seller
{
    public class EditModel : PageModel
    {
        private readonly IAdminSellerService _service;
        public EditModel(IAdminSellerService service)
        {
            _service = service;
        }

        [BindProperty]
        public Shop_Domain.Entities.Seller.Seller Seller { get; set; }

        [BindProperty]
        public IFormFile ContractBirthCertificate { get; set; }

        [BindProperty]
        public IFormFile ContractNationalCard { get; set; }


        public async Task OnGetAsync(int id)
        {
            Seller = await _service.GetSellerById(id);
        }

        public async Task OnPostAsync(int id)
        {
            await _service.EditSeller(Seller, ContractBirthCertificate, ContractNationalCard);
        }
    }
}
