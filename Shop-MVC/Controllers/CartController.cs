using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop_Application.Interfaces;
using Shop_Domain.Entities.Users;
using Shop_Domain.Services.Notification;
using Shop_Domain.ViewModels;

namespace Shop_MVC.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductService _db;
        private readonly HttpContext _httpContext;
        private readonly INotification _notification;
        private readonly IEmailSender _mail;

        public CartController(IProductService db, IHttpContextAccessor httpContext, INotification notification, IEmailSender mail)
        {
            _db = db;
            _httpContext = httpContext.HttpContext;
            _notification = notification;
            _mail = mail;
        }

        public async Task<IActionResult> Index()
        {
            return View("Cart", await _db.GetCartOrderDetail());
        }

        //[HttpPost("/CartP")]
        //public async Task<IActionResult> CartP()
        //{
        //    var model = await _db.GetCartOrderDetail();

        //    return PartialView("_CardOrderDetails", model);
        //}

        [HttpPost("/AddOrderDetailInCart")]
        public async Task<IActionResult> AddOrderDetailInCart(int productId, int productFeatureId)
        {
            await _db.AddOrderDetail(productId, productFeatureId);
            var model = await _db.GetCartOrderDetail();

            return PartialView("_CardOrderDetails", model);
        }

        [HttpPost("/RemoveOrderDetailInCart")]
        public async Task<IActionResult> RemoveOrderDetailInCart(int productId, int productFeatureId)
        {
            await _db.RemoveOrderDetail(productId, productFeatureId);
            var model = await _db.GetCartOrderDetail();

            return PartialView("_CardOrderDetails", model);

        }

        [HttpPost("/FullRemoveOrderDetailInCart")]
        public async Task<IActionResult> FullRemoveOrderDetailInCart(int productId, int productFeatureId)
        {
            await _db.FullRemoveOrderDetail(productId, productFeatureId);
            var model = await _db.GetCartOrderDetail();

            return PartialView("_CardOrderDetails", model);

        }

        [Route("Checkout")]
        public async Task<IActionResult> Checkout()
        {
            return View("ContinueShop", await _db.GetCheckout());
        }

        [HttpPost("CheckoutPost")]
        [Authorize]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (string.IsNullOrEmpty(model.CheckoutPostWithoutAddress.ReceiverFullName) || string.IsNullOrEmpty(model.CheckoutPostWithoutAddress.Ostan) || string.IsNullOrEmpty(model.CheckoutPostWithoutAddress.City) || string.IsNullOrEmpty(model.CheckoutPostWithoutAddress.Postal) || string.IsNullOrEmpty(model.CheckoutPostWithoutAddress.No) || string.IsNullOrEmpty(model.CheckoutPostWithoutAddress.PhoneNumber) || string.IsNullOrEmpty(model.CheckoutPostWithoutAddress.PostCode))
            {
                var m = await _db.GetCheckout();
                model.OrderDetails = m.OrderDetails;
                model.Addresses = m.Addresses;
                model.Discount = m.Discount;
                return View("ContinueShop", model);
            }

            int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
            Address address = new()
            {
                City = model.CheckoutPostWithoutAddress.City,
                NationalCode = model.CheckoutPostWithoutAddress.NationalCode,
                No = model.CheckoutPostWithoutAddress.No,
                Ostan = model.CheckoutPostWithoutAddress.Ostan,
                PhoneNumber = model.CheckoutPostWithoutAddress.PhoneNumber,
                Postal = model.CheckoutPostWithoutAddress.Postal,
                PostCode = model.CheckoutPostWithoutAddress.PostCode,
                ReceiverFullName = model.CheckoutPostWithoutAddress.ReceiverFullName,
                Unit = model.CheckoutPostWithoutAddress.Unit,
                UserId = userId,
                CreateDate = DateTime.Now,
            };

            var addressadd = await _db.AddAddress(address);

            CheckoutPost post = new()
            {
                AddressId = addressadd.AddressId.ToString(),
                Message = model.CheckoutPostWithoutAddress.Message
            };

            var pay = await _db.PaymentReguest(post);
            if (pay.status_code == 201)
            {
                return Redirect(pay.link);
            }

            _notification.AddNotify("لطفا دوباره امتحان کنید", "مشکلی در ثبت سفارش رخ داد", NotificationStatus.Error,timer:0);

            return Redirect("Checkout");
        }

        [HttpPost("PostCheckout")]
        [Authorize]
        public async Task<IActionResult> Checkout(CheckoutViewModel model, int i = 1)
        {
            if (string.IsNullOrEmpty(model.CheckoutPost.AddressId))
            {
                return Redirect("Checkout");
            }

            var pay = await _db.PaymentReguest(model.CheckoutPost);
            if (pay.status_code == 201)
            {
                return Redirect(pay.link);
            }

            _notification.AddNotify("لطفا دوباره امتحان کنید", "مشکلی در ثبت سفارش رخ داد", NotificationStatus.Error, timer: 0);

            return Redirect("Checkout");
        }

        [HttpPost("ReturnPayment")]
        public async Task<IActionResult> ReturnPayment(ReturnToTheAcceptorSiteRes model)
        {
            if (model.status == 10)
            {
                bool res = await _db.PaymentResponse(model);
                await _mail.SendEmailAsync("LusterShop2022@gmail.com", "returnPay", $"----res {res.ToString()}----");

                if (res)
                {
                    _notification.AddNotify("سفارش شما با موفقیت ثبت شد", "ممنون از اعتماد شما", NotificationStatus.Success, timer: 0);

                    return Redirect($"https://print.gal-apar.ir/Home/PrintPage?id={model.order_id}");
                }

                _notification.AddNotify("مشکلی رخ داد", "اگر پول از حساب شما کسر شده در طی 24 ساعته آینده به حسابتان بازمیگردد", NotificationStatus.Error, timer: 0);

                return Redirect("/");
            }
            try
            {
                await _db.ErrorSavePay(model.status);

                _notification.AddNotify("مشکلی رخ داد", "اگر پول از حساب شما کسر شده در طی 24 ساعته آینده به حسابتان بازمیگردد", NotificationStatus.Error, timer: 0);

                return Redirect("/");
            }
            catch
            {
                throw new Exception();
            }
            
        }

        [HttpPost("DiscountSumbit")]
        [Authorize]
        public async Task<IActionResult> Checkout(CheckoutViewModel model, string? i)
        {
            if (string.IsNullOrEmpty(model.DiscountPost.Discount))
            {
                _notification.AddToastNotify("لطفا کد را وارد کنید",status:NotificationStatus.Warning);
                return Redirect("Checkout");
            }

            if (await _db.RecordDiscount(model.DiscountPost.Discount))
            {
                _notification.AddToastNotify("کد تخفیف با موفقیف برای سفارش ثیت شد", status: NotificationStatus.Success);
                return Redirect("Checkout");
            }
            else
            {
                _notification.AddToastNotify("کد تخفیف را به درستی وارد کنید", status: NotificationStatus.Warning);
            }

            return Redirect("Checkout");
        }

        [HttpPost("/HeaderCart")]
        public async Task<IActionResult> HeaderCart()
        {
            return PartialView("_Cart", await _db.GetCartOrdersAsync());
        }

        [HttpPost("/RemoveOrderDetailInHeaderCart")]
        public async Task<IActionResult> RemoveOrderDetailInHeaderCart(int productId, int productFeatureId)
        {
            await _db.RemoveOrderDetail(productId, productFeatureId);
            var model = await _db.GetCartOrdersAsync();

            return PartialView("_Cart", model);
        }

        [Route("Wishlist/{userId?}")]
        public async Task<IActionResult> Wishlist(int userId = 0)
        {
            var model = await _db.GetWishlist(userId);
            if (model.UserId == 0)
            {
                return Redirect("/Account/Login?returnUrl=/Wishlist");
            }
            return View(model);
        }

        [HttpPost("RemoveLike")]
        public async Task RemoveLike(int userId, int productId)
        {
            await _db.RemoveWishlist(userId, productId);

            _notification.AddToastNotify("کالا از لیست خاسته ها حذف شد", status: NotificationStatus.Success);

        }
    }
}
