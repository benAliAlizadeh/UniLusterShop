using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.ViewModels.Admin;

namespace Shop_MVC.Pages.Admin
{
    public class EditModel : PageModel
    {
        private readonly IAdminProductSevice _sevice;
        public EditModel(IAdminProductSevice sevice)
        {
            _sevice = sevice;
        }

        [BindProperty]
        public AdminProductViewModel model { get; set; }

        [BindProperty]
        public int[] selectedCategories { get; set; }
        public async Task OnGetAsync(int id)
        {
            model = await _sevice.GetProduct(id);
        }

        public async Task OnPostAsync()
        {
            //string[] a = Request.Form["selectedCategories"];
            //int[] cats = new int[a.Length];
            //foreach (var item in a)
            //{
            //    cats.Append(int.Parse(item));
            //}
            model.SelectedCategories = selectedCategories;
            await _sevice.EditProduct(model);
            model = await _sevice.GetProduct(model.ProductId);
        }
    }
}
