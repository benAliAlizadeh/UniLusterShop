using Microsoft.AspNetCore.Cors.Infrastructure;
using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces.Admin
{
    public interface IAdminUserService
    {
        Task<IEnumerable<User>> GetUsers();

        Task<User> GetUserById(int id);
        Task<List<Address>> GetAddresses(int id);
    }
}
