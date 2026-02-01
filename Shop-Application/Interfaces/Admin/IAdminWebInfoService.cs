using Shop_Domain.Entities.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces.Admin
{
    public interface IAdminWebInfoService
    {
        Task<WebInfo> GetInfo();
        Task Update(WebInfo webInfo);
    }
}
