using Shop_Domain.Entities.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces.Admin
{
    public interface IAdminSocialSevice
    {
        Task<IEnumerable<Social>> GetSocialsAsync();
        Task<Social> GetSocialByIdAsync(int id);
        Task AddAsync(Social social);
        Task RemoveAsync(int socialId);
        Task EditAsync(Social social);
    }
}
