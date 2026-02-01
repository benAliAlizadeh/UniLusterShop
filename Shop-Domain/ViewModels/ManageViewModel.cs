using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class ManageViewModel
    {
        public List<Address> Addresses { get; set; }
        public UserViewModel User { get; set; }
        public List<OrderViewModel> Orders { get; set; }
        public List<PaymentIdpay> Payments { get; set; }
        public CheckoutPostWithoutAddress? Address { get; set; }

    }
}
