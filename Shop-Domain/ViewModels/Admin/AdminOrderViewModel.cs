using Shop_Domain.Entities.Seller;
using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels.Admin
{
    public class AdminOrderViewModel
    {
        public Order Order { get; set; }
        public User User { get; set; }
        public Address Address { get; set; }
        public PaymentIdpay Payment { get; set; }
        public DiscountCode DiscountCode { get; set; }
        public List<CartOrderDetailsViewModel> OrderDetails { get; set; }

        public decimal AllPrice
        {
            get
            {
                decimal allPrice = 0;
                foreach (var item in OrderDetails)
                {
                    allPrice += item.TotalPrice;
                }
                return allPrice;
            }
        }
    }       
}
