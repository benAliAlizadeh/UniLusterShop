using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Seller;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class SellerRepository : CrudRepository<Seller>, ISellerRepository
    {
        public SellerRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Seller> GetByUserId(int id) => await _context.Sellers
            .Include(c=> c.Products)
            .FirstOrDefaultAsync(c=> c.UserId == id && c.IsActive);
    }
}
