using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class ProductCartDetailViewModel
    {
        public Product Product { get; set; }
        public OrderDetail OrderDetail { get; set; }
        public ProductFeature? ActiveFeature { get; set; }
        public LikedProductToUser? Liked { get; set; }


    }
}
