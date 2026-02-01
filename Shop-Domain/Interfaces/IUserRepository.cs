using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IUserRepository : ICrudRepository<User>
    {
        Task<User?> FindByLoginInformation(string phone, string password);
        Task<bool> IsNumberExsist(string phone);
        Task<int> GetCount();
        Task<int> GetSellerCount();
        Task<User> GetUserByPhone(string phone);

    }
}
