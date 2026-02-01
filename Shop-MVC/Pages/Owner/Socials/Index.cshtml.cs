using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Public;

namespace Shop_MVC.Pages.Owner.Socials
{
    public class IndexModel : PageModel
    {
        private readonly IAdminSocialSevice _sevice;
        public IndexModel(IAdminSocialSevice sevice)
        {
            _sevice = sevice;
        }

        public IEnumerable<Social> Socials { get; set; }
        public async Task OnGetAsync()
        {
            Socials = await _sevice.GetSocialsAsync();
        }

        public async Task OnPostDelete(int id)
        {
            await _sevice.RemoveAsync(id);
            Socials = await _sevice.GetSocialsAsync();
        }

    }
}
