using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Public;

namespace Shop_MVC.Pages.Owner.Socials
{
    public class AddOrEditModel : PageModel
    {
        private readonly IAdminSocialSevice _sevice;
        public AddOrEditModel(IAdminSocialSevice sevice)
        {
            _sevice = sevice;
        }

        [BindProperty]
        public Social Social { get; set; }

        public async Task OnGetAsync(int id = 0)
        {
            if (id > 0)
            {
                Social = await _sevice.GetSocialByIdAsync(id);
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {

            if (Social.SocialId > 0)
            {
                await _sevice.EditAsync(Social);
            }
            else
            {
                await _sevice.AddAsync(Social);
            }

            return Redirect("/owner/Socials");
        }
    }
}
