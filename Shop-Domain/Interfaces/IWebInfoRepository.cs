using Shop_Domain.Entities.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IWebInfoRepository : ICrudRepository<WebInfo>
    {
        Task<WebInfo> GetWebInfo();
    }
}
