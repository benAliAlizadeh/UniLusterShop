using Microsoft.AspNetCore.Http;
using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels.Admin
{
    public class AdminProductViewModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "نام کالا")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "نام صفحه")]
        public string PageTitle { get; set; }

        public int SellerId { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "شرح")]
        public string Description { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "شرح کوتاه")]
        public string ShortDescription { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "برند")]
        public string Made { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "قیمت کالا")]
        public decimal Price { get; set; }

        [Display(Name = "هزینه ارسال")]
        public decimal? ShippingCost { get; set; } = 0;

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "تعداد کالا")]
        public int QuantityInStock { get; set; }

        [Display(Name = "تخفیف")]
        public int? Discount { get; set; } = 0;

        [Display(Name = "دارای تنوع")]
        public string? HasVariety { get; set; }

        public string? Size { get; set; }

        public string? Tags { get; set; }

        public string[]? colors { get; set; }
        public List<Category>? Categories { get; set; }
        public int[]? SelectedCategories { get; set; } 

        public IFormFile? PictureOne { get; set; }
        public IFormFile? PictureTwo { get; set; }
        public IFormFile? PictureThree { get; set; }
        public IFormFile? PictureFour { get; set; }

        public string? Picture1 { get; set; }
        public string? Picture2 { get; set; }
        public string? Picture3 { get; set; }
        public string? Picture4 { get; set; }

        [Display(Name = "فعال است؟")]
        public bool IsActive { get; set; }

    }
}
