using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Product;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class PictureRepository : CrudRepository<Picture>, IPictureRepository
    {
        public PictureRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Picture>? FindByPositionId(int productId, int positionId) => await _context.Pictures.FirstOrDefaultAsync(c=> c.PositionId == positionId && c.ProductId == productId);
    }
}
