using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Product;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class LikedProductToUserRepository : CrudRepository<LikedProductToUser>, ILikedProductToUserRepository
    {
        public LikedProductToUserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<LikedProductToUser?> IsLiked(int userId, int productId) => await _context.LikedProductToUsers.FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        public async Task<List<WishlistViewModel>?> GetLikes(int userId) => await _context.LikedProductToUsers
            .Where(c => c.UserId == userId)
            .Include(c=> c.Product).ThenInclude(c=> c.Pictures)
            .Select(c=> new WishlistViewModel()
            {
                ProductId = c.ProductId,
                Price = c.Product.Price,
                Discount = c.Product.Discount,
                ProductName = c.Product.ProductName,
                PictureName = c.Product.Pictures.FirstOrDefault().Name,
            })
            .ToListAsync();
    }
}
