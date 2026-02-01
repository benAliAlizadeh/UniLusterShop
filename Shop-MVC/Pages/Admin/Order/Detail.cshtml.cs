using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.ViewModels.Admin;

namespace Shop_MVC.Pages.Admin.Order
{
    public class DetailModel : PageModel
    {
        private readonly IAdminOrderService _service;
        public DetailModel(IAdminOrderService service)
        {
            _service = service;
        }

        public AdminOrderViewModel Order { get; set; } 
        public async Task OnGetAsync(int id)
        {
            Order = await _service.GetDetail(id);
        }
    }
}
