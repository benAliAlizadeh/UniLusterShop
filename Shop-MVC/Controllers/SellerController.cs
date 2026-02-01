using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop_Application.Interfaces;
using Shop_Domain.Entities.Users;
using Shop_Domain.Services.Notification;
using Shop_Domain.ViewModels;

namespace Shop_MVC.Controllers
{
    [Authorize]
    public class SellerController : Controller
    {
        private readonly ISellerService _seller;
        private readonly INotification _notification;
        private readonly IEmailSender _mail;
        public SellerController(ISellerService seller, INotification notification, IEmailSender mail)
        {
            _seller = seller;
            _notification = notification;
            _mail = mail;
        }

        [Route("SellerManage")]
        //[Authorize(Roles = "Seller")]

        public async Task<IActionResult> Index()
        {
            return View(await _seller.GetSeller());
        }

        [Route("SellerRegister")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> SellerRegister()
        {
            return View();
        }


        [HttpPost("SellerRegister")]
        public async Task<IActionResult> SellerRegister(SelerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _seller.SellerRegister(model);
                _notification.AddNotify("به جمع همکاران ما خوش اومدید", "درحواست حساب فروشندگی شما با موفقیت ثیت شد و بعد از تایید ادمین فعال خواهد شد", NotificationStatus.Success, NotificationPosition.Center, timer: 0);
            }
            catch
            {
                _notification.AddNotify("مشکلی بجود آمد لطفا بعدا دوباره امتحان کنید",status: NotificationStatus.Error,position: NotificationPosition.Center,timer: 10000);
            }

            return Redirect("/Account/Manage");
        }

        [Route("ManageProducts")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> ManageProducts()
        {
            return View(await _seller.GetSeller());
        }

        [Route("CreateProduct")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> CreateProduct()
        {
            return View();
        }
        [HttpPost("CreateProduct")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> CreateProduct(CreateProductViewModel model, string[]? color)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _seller.CreateProduct(model, color);
            _notification.AddNotify("کالا با موفقیت ثبت شد، بعد از تایید ادمین انتشار خواهد شد🌹",status: NotificationStatus.Success,position: NotificationPosition.Center, timer: 10000);

            return Redirect("/ManageProducts");
        }

        [Route("EditProduct/{productId?}")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> EditProduct(int productId)
        {
            return View(await _seller.GetEditProduct(productId));
        }

        [HttpPost("EditProduct")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> EditProduct(EditProductViewModel model, string[]? color)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            model.colors = color;
            await _seller.EditProduct(model);
            _notification.AddNotify("کالا با موفقیت ویرایش شد🌹", status: NotificationStatus.Success, position: NotificationPosition.Center, timer: 10000);

            return Redirect("/ManageProducts");
        }

        [Route("RequestForContractExtension/{sellerId}")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> RequestForContractExtension(int sellerId)
        {
            _notification.AddNotify("درخواست تمدید قرارداد شما با موفقیت ارسال شد", status: NotificationStatus.Success, position: NotificationPosition.Center, timer: 10000);
            await _mail.SendEmailAsync("LusterShop2022@gmail.com", "تمدید قرارداد", $"seller: {sellerId}", true);

            return Redirect("/SellerManage");
        }

        [Route("SettlementRequest/{sellerId}")]
        [Authorize(Roles = "Seller")]
        public async Task<IActionResult> SettlementRequest(int sellerId)
        {
            _notification.AddNotify("درخواست تصویه حساب شما با موفقیت ارسال شد", status: NotificationStatus.Success, position: NotificationPosition.Center, timer: 10000);
            await _mail.SendEmailAsync("LusterShop2022@gmail.com", "تصویه حساب", $"seller: {sellerId}", true);

            return Redirect("/SellerManage");
        }
    }
}
