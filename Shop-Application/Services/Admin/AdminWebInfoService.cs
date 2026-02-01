using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Public;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services.Admin
{
    public class AdminWebInfoService : IAdminWebInfoService
    {
        private readonly IWebInfoRepository _WebDb;
        public AdminWebInfoService(IWebInfoRepository WebDb)
        {
            _WebDb = WebDb;
        }
        public async Task<WebInfo> GetInfo()
        {
            return await _WebDb.GetWebInfo();
        }

        public async Task Update(WebInfo webInfo)
        {
            var info = await GetInfo();

            info.Location = webInfo.Location;
            info.PhoneNumber = webInfo.PhoneNumber;
            info.PhoneNumber2 = !string.IsNullOrEmpty(webInfo.PhoneNumber2) ? webInfo.PhoneNumber2 : "";
            info.Address = webInfo.Address;
            info.AboutUsShortText = webInfo.AboutUsShortText;
            info.AboutUsText = webInfo.AboutUsText;
            info.Email = webInfo.Email;
            info.Name = !string.IsNullOrEmpty(webInfo.Name) ? webInfo.Name : "";

            await _WebDb.UpdateAsync(info);
            await _WebDb.SaveChangesAsync();
        }
    }
}
