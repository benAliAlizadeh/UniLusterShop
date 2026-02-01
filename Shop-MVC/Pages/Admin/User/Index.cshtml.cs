using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Users;

namespace Shop_MVC.Pages.Admin.User
{
    public class IndexModel : PageModel
    {
        private readonly IAdminUserService _service;
        public IndexModel(IAdminUserService service)
        {
            _service = service;
        }

        public IEnumerable<Shop_Domain.Entities.Users.User> Users { get; set; }

        public async Task OnGetAsync()
        {
            Users = await _service.GetUsers();
        }
    }
}
