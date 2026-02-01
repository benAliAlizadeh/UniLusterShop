using Microsoft.AspNetCore.Http;
using Shop_Domain.Entities.Users;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface IAccountService
    {
        Task<bool> IsValidNumber(string number);
        Task<bool> IsNumberExist(string number);
        Task<bool> IsValidEmail(string email);

        Task<User> UserRegisterByPhone(string phone);
        Task<RegisterPhoneConfirmationViewModel> GetPhoneConfirmationView(string phone);
        Task<User> ActiveUser(RegisterPassAndName model);
        Task<bool> UserLogin(LoginViewModel model);
        Task<bool> UserLogout();

        Task<User> ChangePassword(ChangePassViewModel model);

        string PersianToEnglish(string persianStr);
    }
}
