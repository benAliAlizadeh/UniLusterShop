using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services.Admin
{
    public class AdminUserService : IAdminUserService
    {
        private readonly IUserRepository _user;
        private readonly IAddressRepository _add;
        public AdminUserService(IUserRepository user, IAddressRepository add)
        {
            _user = user;
            _add = add;
        }

        public async Task<List<Address>> GetAddresses(int id)
        {
            return await _add.GetUserAddresses(id);
        }

        public async Task<User> GetUserById(int id)
        {
            return await _user.FindByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _user.GetAllAsync();
        }
    }
}
