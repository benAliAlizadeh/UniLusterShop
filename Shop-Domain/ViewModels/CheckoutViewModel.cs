using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class CheckoutViewModel
    {
        public List<Address> Addresses { get; set; }

        public decimal Discount { get; set; } = 0;

        public CheckoutPostWithoutAddress CheckoutPostWithoutAddress { get; set; }
        public CheckoutPost CheckoutPost { get; set; }

        public List<CartOrderDetailsViewModel> OrderDetails { get; set; }

        public DiscountPost DiscountPost { get; set; }
    }

    public class CheckoutPostWithoutAddress
    {
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "استان")]
        public string Ostan { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "شهر")]
        public string City { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "آدرس")]
        public string Postal { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "پلاک")]
        public string No { get; set; }

        [Display(Name = "واحد")]
        public string? Unit { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "نام کامل گیرنده")]
        public string ReceiverFullName { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "شماره همراه")]
        public string PhoneNumber { get; set; }

        [Display(Name = "کد ملی")]
        [MaxLength(10, ErrorMessage = "{0} باید 10 رقم باشد")]
        public string? NationalCode { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "کد پستی")]
        public string PostCode { get; set; }

        //order
        [Display(Name = "یادداشت")]
        public string? Message { get; set; }

    }

    public class CheckoutPost
    {
        [Display(Name = "آدرس")]
        public string? AddressId { get; set; }

        //order
        [Display(Name = "یادداشت")]
        public string? Message { get; set; }

    }

    public class DiscountPost
    {
        //order
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "یادداشت")]
        public string Discount { get; set; }

    }
}
