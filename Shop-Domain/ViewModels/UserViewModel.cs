using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class UserViewModel
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "لطفا {0} خود را وارد کنید")]
        [Display(Name = "نام")]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Display(Name = "ایمیل")]
        [MaxLength(350)]
        [EmailAddress(ErrorMessage = "لطفا {0} خود را به درستی وارد کنید")]
        public string? Email { get; set; }

        [MaxLength(20)]
        [Required(ErrorMessage = "لطفا {0} خود را وارد کنید")]
        [Display(Name = "شماره موبایل")]
        public string? PhoneNumber { get; set; }

        [MaxLength(11, ErrorMessage = "{0} نباید بیشتر از 11 کاراکتر باشد ")]
        [Display(Name = "تلفن ثابت")]
        public string? Telephone { get; set; }

        [StringLength(10,ErrorMessage = "{0} را به درستی وارد کنید")]
        [Display(Name = "کد ملی")]
        public string? NationalCode { get; set; }

        [MaxLength(150,ErrorMessage = "{0} نباید بیشتر از 150 کاراکتر باشد ")]
        [Display(Name = "بایو")]
        public string? Bio { get; set; }

        [MaxLength(60, ErrorMessage = "{0} نباید بیشتر از 60 کاراکتر باشد ")]
        [Display(Name = "شغل")]
        public string? Work { get; set; }

        [Display(Name = "تاریخ تولد")]
        [MaxLength(10, ErrorMessage = "{0} را به درستی وارد کنید")]
        public string? BirthDay { get; set; }

        [MinLength(25, ErrorMessage = "{0} را به درستی وارد کنید")]
        [MaxLength(25, ErrorMessage = "{0} را به درستی وارد کنید")]
        [Display(Name = "شماره شبا")]
        public string? ShabaNumber { get; set; }

        public IFormFile? Image { get; set; }

        public DateTime RegisterDateTime { get; set; }
        public string? ImageName { get; set; }
        public string? Role { get; set; }

    }
}
