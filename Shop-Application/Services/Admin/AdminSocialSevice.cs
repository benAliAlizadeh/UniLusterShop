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
    public class AdminSocialSevice : IAdminSocialSevice
    {
        private readonly ISocialRepository _db;
        public AdminSocialSevice(ISocialRepository db)
        {
            _db = db;
        }

        public async Task AddAsync(Social social)
        {
            await _db.AddAsync(social);
            await _db.SaveChangesAsync();
        }

        public async Task EditAsync(Social social)
        {
            await _db.UpdateAsync(social);
            await _db.SaveChangesAsync();
        }

        public async Task<Social> GetSocialByIdAsync(int id)
        {
            return await _db.FindByIdAsync(id);
        }

        public async Task<IEnumerable<Social>> GetSocialsAsync()
        {
            return await _db.GetAllAsync();
        }

        public async Task RemoveAsync(int socialId)
        {
            await _db.DeleteAsync(socialId);
            await _db.SaveChangesAsync();
        }
    }
}
