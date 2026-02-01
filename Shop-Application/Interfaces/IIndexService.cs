using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Public;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface IIndexService
    {
        Task<IndexViewModel> GetIndexData();

        Task<IEnumerable<Social>> GetSocials();
        Task<ContactUsViewModel> GetContactUs();
        Task<bool> AddMessage(MessageViewModel model);
        Task<AboutUsViewModel> GetAboutUs();
        Task AddEmail(string email);
        Task<string> GetPhone();
        Task<string> GetEmail();
        Task<CategoreisViewModel> GetCategoreis();

        Task<bool> EmailExist(string email);
    }
}
