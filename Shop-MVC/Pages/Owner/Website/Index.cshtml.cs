using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Public;

namespace Shop_MVC.Pages.Owner.Website
{
    public class IndexModel : PageModel
    {
        private readonly IAdminWebInfoService _service;
        public IndexModel(IAdminWebInfoService service)
        {
            _service = service;
        }

        [BindProperty]
        public WebInfo WebInfo { get; set; }

        public async Task OnGet()
        {
            WebInfo = await _service.GetInfo();
        }

        public async Task OnPost()
        {
            await _service.Update(WebInfo);
        }
    }
}
