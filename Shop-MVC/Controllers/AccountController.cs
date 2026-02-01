using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop_Application.Interfaces;
using Shop_Domain.Services.Notification;
using Shop_Domain.ViewModels;

namespace Shop_MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _service;
        private readonly IManageService _manage;
        private readonly string _CodeKey = "$iPLsWtX62";
        private readonly ILogger<HomeController> _logger;
        private readonly INotification _notification;
        private readonly HttpContext _httpContext;

        public AccountController(IAccountService service, ILogger<HomeController> logger, IManageService manage, INotification notification, IHttpContextAccessor httpContent)
        {
            _service = service;
            _logger = logger;
            _manage = manage;
            _notification = notification;
            _httpContext = httpContent.HttpContext;
        }
        //[Route("login-register")]
        public async Task<IActionResult> Register(string? returnUrl = "/")
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = "/")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.PhoneNumber = _service.PersianToEnglish(model.PhoneNumber);

            if (!await _service.IsValidNumber(model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "شماره موبایل خود را به درستی وارد کنید");
                return View(model);
            }

            if (await _service.IsNumberExist(model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "شماره موبایل از قبل ثبت نام کرده");
                return View(model);
            }

            try
            {
                var res = await _service.GetPhoneConfirmationView(model.PhoneNumber);
                return View("RegisterPhoneConfirmation", res);
                if (res == null)
                {
                    ModelState.AddModelError("PhoneNumber", "مشکلی در ارسال به وجود آمد");
                    return View(model);
                }
            }
            catch
            {
                ModelState.AddModelError("PhoneNumber", "مشکلی در ارسال به وجود آمد");
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPhoneConfirmation(RegisterPhoneConfirmationViewModel model, string? returnUrl = "/")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var code = _httpContext.Session.GetString(_CodeKey);
            if (model.UserConfirmationCode != code)
            {
                ModelState.AddModelError("UserConfirmationCode", "کد تایید اشتباه است");
                return View(model);
            }
            var user = await _service.UserRegisterByPhone(model.PhoneNumber);
            RegisterPassAndName m = new()
            {
                UserId = user.UserId,
                PhoneNumber = model.PhoneNumber,
            };
            return View("completUserInformation", m);
        }

        [HttpPost]
        public async Task<IActionResult> completUserInformation(RegisterPassAndName model, string? returnUrl = "/")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _service.ActiveUser(model);

            LoginViewModel login = new()
            {
                Password = user.Password,
                PhoneNumber = user.PhoneNumber,
            };
            await _service.UserLogin(login);

            _notification.AddToastNotify("خوش اومدی عزیز", "تمامی محصولات در بخش <a href='/Products'>فروشگاه</a> برای شما نمایان است", NotificationStatus.Success);

            return Redirect(((string.IsNullOrEmpty(returnUrl)) ? "/" : returnUrl));
        }

        public async Task<IActionResult> Login(string? returnUrl = "/")
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = "/")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.PhoneNumber = _service.PersianToEnglish(model.PhoneNumber);

            if (!await _service.IsValidNumber(model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "شماره موبایل خود را به درستی وارد کنید");
                return View(model);
            }

            var user = await _service.UserLogin(model);
            if (user == false)
            {
                ModelState.AddModelError("PhoneNumber", "شماره موبایل یا رمز عبور اشتباه میباشد");
                return View(model);
            }

            _notification.AddToastNotify("خوش اومدی عزیز", "تمامی محصولات در بخش <a href='/Products'>فروشگاه</a> برای شما نمایان است", NotificationStatus.Success);
            _logger.LogInformation("User {Email} logged in at {Time}.",
                model.PhoneNumber, DateTime.UtcNow);

            return Redirect((string.IsNullOrEmpty(returnUrl))? "/" : returnUrl);
        }

        public async Task<IActionResult> Logout()
        {
            await _service.UserLogout();
            return Redirect("/");
        }

        public async Task<IActionResult> PasswordReset(string? returnUrl = "/")
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PasswordReset(RegisterViewModel model, string? returnUrl = "/")
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.PhoneNumber = _service.PersianToEnglish(model.PhoneNumber);

            if (!await _service.IsValidNumber(model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "شماره موبایل خود را به درستی وارد کنید");
                return View(model);
            }

            if (!await _service.IsNumberExist(model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "شماره موبایل در سایت ثبت نام نکرده");
                return View(model);
            }

            try
            {
                var res = await _service.GetPhoneConfirmationView(model.PhoneNumber);
                return View("ResetPhoneConfirmation", res);

                if (res == null)
                {
                    ModelState.AddModelError("PhoneNumber", "مشکلی در ارسال به وجود آمد");
                    return View(model);
                }
            }
            catch
            {
                ModelState.AddModelError("PhoneNumber", "مشکلی در ارسال به وجود آمد");
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetPhoneConfirmation(RegisterPhoneConfirmationViewModel model, string? returnUrl = "/")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var code = _httpContext.Session.GetString(_CodeKey);
            if (model.UserConfirmationCode != code)
            {
                ModelState.AddModelError("UserConfirmationCode", "کد تایید اشتباه است");
                return View(model);
            }

            ChangePassViewModel m = new()
            {
                Password = model.PhoneNumber
            };
            return View("ChangePassword", m);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePassViewModel model, string? returnUrl = "/")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _service.ChangePassword(model);

            LoginViewModel login = new()
            {
                Password = user.Password,
                PhoneNumber = user.PhoneNumber,
            };
            await _service.UserLogin(login);

            _notification.AddToastNotify("خوش اومدی عزیز", "تمامی محصولات در بخش <a href='/Products'>فروشگاه</a> برای شما نمایان است", NotificationStatus.Success);


            return Redirect(((string.IsNullOrEmpty(returnUrl)) ? "/" : returnUrl));
        }

        [Authorize]
        public async Task<IActionResult> Manage()
        {
            return View(await _manage.Manage());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Manage(ManageViewModel model)
        {
            if (string.IsNullOrEmpty(model.User.FullName) || model.User.UserId == null)
            {
                var m = await _manage.Manage();
                model.Addresses = m.Addresses;
                model.Payments = m.Payments;
                model.Orders = m.Orders;

                _notification.AddToastNotify("لطفا اطلاعات کامل وارد کنید", status: NotificationStatus.Warning);

                return View(model);
            }

            //if (!string.IsNullOrEmpty(model.User.BirthDay))
            //{
            //    if (!await _manage.IsValidDate(model.User.BirthDay))
            //    {
            //        ModelState.AddModelError("BirthDay", "تاریخ تولد را به درستی واردد کنید");
            //        // alert
            //        var m = await _manage.Manage();
            //        model.Addresses = m.Addresses;
            //        model.Payments = m.Payments;
            //        model.Orders = m.Orders;
            //        return View(model);
            //    }
            //}

            try
            {
                await _manage.UpdateUser(model.User);

                _notification.AddToastNotify("اطاعات با موفقیت بروز شد", status: NotificationStatus.Success);

            }
            catch
            {
                _notification.AddToastNotify("مشکلی در ثبت بوجود آمد", status: NotificationStatus.Error);

            }


            return Redirect("Manage");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> _AddAddress(CheckoutPostWithoutAddress model)
        {
            if (!ModelState.IsValid)
            {
                _notification.AddToastNotify("لطفا اطلاعات کامل وارد کنید", status: NotificationStatus.Warning);
                return Redirect("Manage");
            }

            try
            {
                await _manage.AddAddress(model);

                _notification.AddToastNotify("آدرس با موفقیت ثبت شد", status: NotificationStatus.Success);

            }
            catch
            {
                _notification.AddToastNotify("مشکلی در ثبت بوجود آمد", status: NotificationStatus.Error);
            }

            return Redirect("Manage");
        }
    }
}
