using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Users;

namespace Shop_MVC.Pages.Admin.User
{
    public class EditModel : PageModel
    {
        private readonly IAdminUserService _service;
        public EditModel(IAdminUserService service)
        {
            _service = service;
        }

        [BindProperty]
        public Shop_Domain.Entities.Users.User User { get; set; }

        public List<Address> Addresses { get; set; }
        public async Task OnGetAsync(int id)
        {
            User = await _service.GetUserById(id);
            Addresses = await _service.GetAddresses(id);
        }
    }
}
