using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class UserRepository : CrudRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> FindByLoginInformation(string phone, string password) => await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(c => c.IsActive && c.PhoneNumber == phone && c.Password == password);

        public async Task<int> GetCount() => await _context.Users.CountAsync();

        public async Task<int> GetSellerCount() => await _context.Users.CountAsync(c=> c.RoleId == (int)RoleEnum.Seller);

        public async Task<bool> IsNumberExsist(string phone) => await _context.Users.AnyAsync(c => c.IsActive && c.PhoneNumber == phone);
        public async Task<User> GetUserByPhone(string phone) => await _context.Users.FirstOrDefaultAsync(c => c.PhoneNumber == phone && c.IsActive);
    }
}
