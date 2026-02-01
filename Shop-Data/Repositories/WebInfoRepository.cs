using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Public;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class WebInfoRepository : CrudRepository<WebInfo>, IWebInfoRepository
    {
        public WebInfoRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<WebInfo> GetWebInfo()
        {
            return await _context.WebInfos.FirstOrDefaultAsync(c => c.IsActive);
        }
    }
}
