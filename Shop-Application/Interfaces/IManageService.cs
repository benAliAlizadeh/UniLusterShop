using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface IManageService
    {
        Task<ManageViewModel> Manage();
        Task UpdateUser(UserViewModel model);
        Task AddAddress(CheckoutPostWithoutAddress model);
        Task<bool> IsValidDate(string date);

    }
}
