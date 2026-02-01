using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class CreateProductViewModel
    {
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "نام کالا")]
        public string ProductName { get; set; }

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

        public bool IsHasColor { get; set; }
        public bool IsHasSize { get; set; }

        public string? Size { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "عکس اول")]
        public IFormFile PictureOne { get; set; }

        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [Display(Name = "عکس دوم")]
        public IFormFile PictureTwo { get; set; }
        public IFormFile? PictureThree { get; set; }
        public IFormFile? PictureFour { get; set; }


    }

    public class EditProductViewModel
    {
        public int ProductId { get; set; }
        
        [Display(Name = "نام کالا")]
        public string? ProductName { get; set; }

        [Display(Name = "شرح")]
        public string? Description { get; set; }

        [Display(Name = "شرح کوتاه")]
        public string? ShortDescription { get; set; }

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

        public string? HasVariety { get; set; }

        public string? Size { get; set; }

        public string[]? colors { get; set; }

        public IFormFile? PictureOne { get; set; }
        public IFormFile? PictureTwo { get; set; }
        public IFormFile? PictureThree { get; set; }
        public IFormFile? PictureFour { get; set; }

        public string? Picture1 { get; set; }
        public string? Picture2 { get; set; }
        public string? Picture3 { get; set; }
        public string? Picture4 { get; set; }


    }
}
