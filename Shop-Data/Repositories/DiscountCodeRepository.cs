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
    public class DiscountCodeRepository : CrudRepository<DiscountCode> , IDiscountCodeRepository
    {
        public DiscountCodeRepository(AppDbContext context) : base(context)
        {
        }


        public async Task<DiscountCode> GetDiscountCodeById(int id)
        {
            return await _context.DiscountCodes.FirstOrDefaultAsync(c => c.DiscountCodeId == id);
        }
        public async Task<DiscountCode>? GetDiscountCodeByCode(string code, int userId)
        {
            return await _context.DiscountCodes.FirstOrDefaultAsync(c => c.IsActive && c.Code == code && c.UserId == userId);
        }
    }
}
