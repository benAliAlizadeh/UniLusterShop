using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "لطفا {0} خود را وارد کنید")]
        [Display(Name = "شماره موبایل")]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; }
    }
    public class RegisterPhoneConfirmationViewModel
    {

        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = " {0} خود را وارد کنید")]
        [Display(Name = "کد تایید")]
        [MaxLength(5)]
        [MinLength(5)]
        //[Compare("ConfirmationCode", ErrorMessage = "کد تایید را به درستی وارد کنید")]
        public string UserConfirmationCode { get; set; }
    }

    public class RegisterPassAndName
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "لطفا {0} خود را وارد کنید")]
        [Display(Name = "نام کامل")]
        public string FullName { get; set; }


        [Required(ErrorMessage = " {0} خود را وارد کنید")]
        [Display(Name = "رمز عبور")]
        [DataType(DataType.Password)]
        [MinLength(4,ErrorMessage = "{0} حداقل باید چهار حرف داشته باشد")]
        public string Password { get; set; }

        [Required(ErrorMessage = " {0} خود را وارد کنید")]
        [Display(Name = "تکرار رمز عبور")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "رمز عبور ها باهم مطابقت ندارن")]
        public string RePassword { get; set; }

        public string PhoneNumber { get; set; }

    }

    public class ChangePassViewModel
    {
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = " {0} خود را وارد کنید")]
        [Display(Name = "رمز عبور")]
        [DataType(DataType.Password)]
        [MinLength(4, ErrorMessage = "{0} حداقل باید چهار حرف داشته باشد")]
        public string Password { get; set; }

        [Required(ErrorMessage = " {0} خود را وارد کنید")]
        [Display(Name = "تکرار رمز عبور")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "رمز عبور ها باهم مطابقت ندارن")]
        public string RePassword { get; set; }

    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "لطفا {0} خود را وارد کنید")]
        [Display(Name = "شماره موبایل")]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; } 

        [Required(ErrorMessage = " {0} خود را وارد کنید")]
        [Display(Name = "رمز عبور")]
        [DataType(DataType.Password)]
        [MinLength(4, ErrorMessage = "{0} حداقل باید چهار حرف داشته باشد")]
        public string Password { get; set; }
    }
}
