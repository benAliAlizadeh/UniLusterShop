using Shop_Domain.Entities.Product;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface ILikedProductToUserRepository : ICrudRepository<LikedProductToUser>
    {
        Task<LikedProductToUser?> IsLiked(int userId, int productId);
        Task<List<WishlistViewModel>?> GetLikes(int userId);
    }
}
