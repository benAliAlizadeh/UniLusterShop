using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class SelerViewModel
    {
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(50, ErrorMessage = "{0} باید کمتر از {1} باید")]
        [Display(Name = "اسم فروشگاه")]
        public string StoreName { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "توضیح کوتاه")]
        public string StoreDescription { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(10, ErrorMessage = "{0} را به درستی وارد کنید")]
        [MinLength(10, ErrorMessage = "{0} را به درستی وارد کنید")]
        [Display(Name = "کد ملی")]
        public string NationalCode { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "آدرس خود")]
        public string StoreAddress { get; set; }

        [Required(ErrorMessage = "لطفا {0} را انتخاب کنید")]
        [Display(Name = "کد ملی")]
        public IFormFile ContractNationalCard { get; set; }

        [Required(ErrorMessage = "لطفا {0} را انتخاب کنید")]
        [Display(Name = "شناسنامه")]
        public IFormFile ContractBirthCertificate { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MinLength(25, ErrorMessage = "{0} را به درستی وارد کنید")]
        [MaxLength(25, ErrorMessage = "{0} را به درستی وارد کنید")]
        [Display(Name = "شماره شبا")]
        public string ShabaNumber { get; set; }
    }
}
