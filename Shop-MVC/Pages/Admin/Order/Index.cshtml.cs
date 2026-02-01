using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Users;

namespace Shop_MVC.Pages.Admin.Order
{
    public class IndexModel : PageModel
    {
        private readonly IAdminOrderService _service;
        public IndexModel(IAdminOrderService service)
        {
            _service = service;
        }

       
        public List<Shop_Domain.Entities.Users.Order> Orders { get; set; }
        public async Task OnGetAsync()
        {
            Orders = await _service.GetOrders();
        }
    }
}
