using Microsoft.AspNetCore.Mvc;
using Shop_Application.Interfaces;
using Shop_MVC.Models;
using System.Diagnostics;
using Shop_Domain.ViewModels;
using Shop_Domain.Entities.Product;
using Shop_Domain.Services.Notification;
using Newtonsoft.Json;

namespace Shop_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IIndexService _db;
        private readonly INotification _notification;
        private readonly IAccountService _ac;

        public HomeController(ILogger<HomeController> logger, IIndexService db, INotification notification, IAccountService ac)
        {
            _logger = logger;
            _db = db;
            _notification = notification;
            _ac = ac;
        }

        public async Task<IActionResult> Index()
        {
            _notification.AddToastNotify("خوش اومدی عزیز", "تمامی محصولات در بخش <a href='/Products'>فروشگاه</a> برای شما نمایان است", NotificationStatus.Info, NotificationPosition.TopRight);
            return View(await _db.GetIndexData());
        }

        [Route("AboutUs")]
        public async Task<IActionResult> AboutUs() => View(await _db.GetAboutUs());

        [Route("ContactUs")]
        public async Task<IActionResult> ContactUs() => View(await _db.GetContactUs());

        [HttpPost("ContactUs")]
        public async Task<IActionResult> ContactUs(ContactUsViewModel model)
        {
            if (string.IsNullOrEmpty(model.Message.Title) || string.IsNullOrEmpty(model.Message.Text) || string.IsNullOrEmpty(model.Message.Name) || string.IsNullOrEmpty(model.Message.Email))
            {
                var m = await _db.GetContactUs();
                model.WebInfo = m.WebInfo;
                return View(model);
            }

            if (await _db.AddMessage(model.Message))
            {
                _notification.AddNotify("با تشکر", "پیام شما با موفقیت ثبت شد");
            }
            else
            {
                _notification.AddNotify("ناموفق", "مشکلی در ثبت پیام بوجود اومد", NotificationStatus.Error);

            }


            return View(await _db.GetContactUs());
        }

        [Route("Socials")]
        public async Task<IActionResult> Socials() => PartialView("_Socials", await _db.GetSocials());

        [Route("Phone")]
        public async Task<IActionResult> Phone() => PartialView("_String", await _db.GetPhone());

        [Route("Email")]
        public async Task<IActionResult> Email() => PartialView("_String", await _db.GetEmail());

        [Route("HeaderCtaregories")]
        public async Task<IActionResult> HeaderCtaregories() => PartialView("_HeaderGroups", await _db.GetCategoreis());

        [Route("FooterCtaregories")]
        public async Task<IActionResult> FooterCtaregories() => PartialView("_FooterGroups", await _db.GetCategoreis());

        [HttpPost("AddEmail")]
        public async Task<IActionResult> AddEmail(string email)
        {
            try
            {

                if (!string.IsNullOrEmpty(email))
                {
                    if (await _ac.IsValidEmail(email))
                    {
                        bool exist = await _db.EmailExist(email);
                        if (exist)
                        {
                            _notification.AddToastNotify(email + "قبلا وارد خبرنامه شده", status: NotificationStatus.Info);
                        }
                        else
                        {
                            await _db.AddEmail(email);

                            _notification.AddToastNotify(email + "به خبرنامه اضافه شد");
                        }

                    }
                    else
                    {
                        _notification.AddToastNotify("ایمیل را به درستی وارد کنید", status: NotificationStatus.Warning);
                    }
                }

                return Redirect("/");
            }
            catch
            {
                _notification.AddToastNotify("مشکلی در ثبت پیام بوجود آمد", status: NotificationStatus.Warning);

                return Redirect("/");
            }
        }

        [Route("Error/{code}")]
        public IActionResult Error(int code)
        {
            return PartialView(code);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}