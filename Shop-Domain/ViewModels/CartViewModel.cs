using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class CartViewModel
    {
        public List<CartOrderDetailsViewModel> CartOrderDetails { get; set; }
        public decimal AllPrice { get 
            { 
                decimal allPrice = 0;
                foreach (var item in CartOrderDetails)
                {
                    allPrice += item.TotalPrice;
                }
                return allPrice; 
            } 
        }

    }

    public class CartOrderDetailsViewModel
    {
        public int? OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public int SellerId { get; set; }
        public int QuantityInStock { get; set; }
        public int? ProductFeatureId { get; set; }
        public string? ProductFeatureTitle { get; set; }

        public int Count { get; set; }
        public decimal Price { get; set; }
        public decimal ShippingCost { get; set; }

        public decimal TotalPrice { get { return Price * Count; } }


        public string ProductName { get; set; }
        public string? PictureName { get; set; }

    }
}
