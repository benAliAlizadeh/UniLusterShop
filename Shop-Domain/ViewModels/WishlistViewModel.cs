using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{

    public class Wishlist
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public bool IsUserSelf { get; set; }

        public List<WishlistViewModel> Wishlists { get; set; }
    }
    public class WishlistViewModel
    {
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public string ProductName { get; set; }
        public string? PictureName { get; set; }
        public int Discount { get; set; }
    }
}
