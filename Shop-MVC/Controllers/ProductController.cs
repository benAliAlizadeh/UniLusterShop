using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop_Application.Interfaces;
using Shop_Domain.Services.Notification;
using Shop_Domain.ViewModels;

namespace Shop_MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _db;
        private readonly INotification _notification;

        public ProductController(IProductService db, INotification notification)
        {
            _db = db;
            _notification = notification;
        }

        [Route("/Products")]
        public async Task<IActionResult> Products()
        {
            ViewBag.pageId = 1;
            var count = await _db.GetCount();
            ViewBag.PageCount = count / 30;
            ViewBag.PageNum = 1;
            ViewBag.txtProductCount = count;
            return View(await _db.GetView());
        }

        [Route("/ProductsFor")]
        public async Task<IActionResult> SearchProducts(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                return Redirect("/Products");
            }
            var model = await _db.GetViewBySrearch(search);
            ViewBag.pageId = 1;
            ViewBag.PageCount = model.ProductCount / 30;
            if (model.ProductCount == 0)
            {
                ViewBag.notFoundSearchtxt = "متاسفانه چیزی برای جستجوی شما پیدا نشد";
            }
            ViewBag.PageNum = 1;
            ViewBag.txtSearch = search;
            ViewBag.txtProductCount = model.ProductCount;
            return View("Products", model);
        }

        [Route("/Seller/{sellerId}")]
        public async Task<IActionResult> SellerProducts(int sellerId)
        {
            var model = await _db.GetViewBySeller(sellerId);
            ViewBag.pageId = 1;
            ViewBag.PageCount = model.ProductCount / 30;
            ViewBag.PageNum = 1;
            ViewBag.txtSeller = sellerId;
            ViewBag.txtProductCount = model.ProductCount;
            return View("Products", model);
        }

        [Route("/Category/{categoryId}")]
        public async Task<IActionResult> ProductsByCategories(int categoryId, string category)
        {
            var model = await _db.GetViewByCategory(categoryId, category);
            ViewBag.pageId = 1;
            ViewBag.PageCount = model.ProductCount / 30;
            ViewBag.PageNum = 1;
            ViewBag.txtCategory = category;
            ViewBag.txtCategoryId = categoryId;
            ViewBag.txtProductCount = model.ProductCount;
            return View("Products", model);
        }

        [HttpPost("/ProductsView/{sortBy?}")]
        public async Task<IActionResult> ProductsView(string? sortBy = null, int pageId = 1)
        {
            ViewBag.pageId = pageId;
            var count = await _db.GetCount();
            ViewBag.PageCount = count / 30;
            ViewBag.PageNum = pageId;
            ViewBag.SortBy = sortBy;
            ViewBag.txtProductCount = count;
            return PartialView("_ProductsView", await _db.GetProducts(sortBy, pageId));
        }

        [HttpPost("/SellerProductsView/{sortBy?}")]
        public async Task<IActionResult> SellerProductsView(string? sortBy, int pageId, int sellerId)
        {
            var model = await _db.GetSellerProducts(sortBy, pageId, sellerId);
            ViewBag.pageId = 1;
            ViewBag.PageCount = model.ProductsCount / 30;
            ViewBag.SortBy = sortBy;
            ViewBag.PageNum = pageId;
            ViewBag.txtSeller = sellerId;
            ViewBag.txtProductCount = model.ProductsCount;
            return PartialView("_ProductsView", model.Products);
        }

        [HttpPost("/SrearchProductsView/{sortBy?}")]
        public async Task<IActionResult> SrearchProductsView(string? sortBy = null, int pageId = 1, string search = null)
        {
            var model = await _db.GetSearchProducts(search, sortBy, pageId);
            ViewBag.pageId = pageId;
            ViewBag.PageCount = model.ProductsCount / 30;
            if (model.ProductsCount == 0)
            {
                ViewBag.notFoundSearchtxt = "متاسفانه چیزی برای جستجوی شما پیدا نشد";
            }
            ViewBag.SortBy = sortBy;
            ViewBag.PageNum = pageId;
            ViewBag.txtSearch = search;
            ViewBag.txtProductCount = model.ProductsCount;
            return PartialView("_ProductsView", model.Products);
        }

        [HttpPost("/CategoryProductsView/{sortBy?}")]
        public async Task<IActionResult> CategoryProductsView(string? sortBy, int pageId, int categoryId, string category)
        {
            var model = await _db.GetCategoryProducts(sortBy, pageId, categoryId, category);
            ViewBag.pageId = 1;
            ViewBag.PageCount = model.ProductsCount / 30;
            ViewBag.SortBy = sortBy;
            ViewBag.PageNum = pageId;
            ViewBag.txtCategory = category;
            ViewBag.txtCategoryId = categoryId;
            ViewBag.txtProductCount = model.ProductsCount;
            return PartialView("_ProductsView", model.Products);
        }

        [HttpPost("/FilterPriceProducts")]
        public async Task<IActionResult> FilterPriceProducts(int pageId = 1, int categoryId = 0, string? category = null, string? search = null, decimal maxPrice = 0, decimal minPrice = 0)
        {
            var model = await _db.GetFilterPriceProducts(pageId, categoryId, category, search, maxPrice, minPrice);
            ViewBag.pageId = pageId;
            ViewBag.PageCount = model.ProductCount / pageId;
            ViewBag.PageNum = pageId;
            ViewBag.txtCategory = category;
            ViewBag.txtCategoryId = categoryId;
            ViewBag.txtSearch = search;
            ViewBag.txtMaxPrice = maxPrice;
            ViewBag.txtMinPrice = minPrice;
            ViewBag.txtProductCount = model.ProductCount;
            return PartialView("_ProductsView", model.Products);
        }


        //Detail
        [Route("Product/{id}")]
        public async Task<IActionResult> ProductDetail(int id, string product)
        {
            return View(await _db.GetProductDetail(id));
        }

        [HttpPost("/Product")]
        public async Task<IActionResult> ProductDetail(ProductDetailViewModel model)
        {
            if (string.IsNullOrEmpty(model.Comment.CommentBody))
            {
                var m = await _db.GetProductDetail(model.Comment.ProductId);
                model.RelatedProducts = m.RelatedProducts;
                model.ProductCartDetailViewModel = m.ProductCartDetailViewModel;

                return View(model);
            }

            try
            {
                await _db.AddComment(model.Comment);

                _notification.AddToastNotify("کامنت شما با موفقیت ثبت شد", status: NotificationStatus.Success);

            }
            catch
            {
                _notification.AddToastNotify("مشکلی در ثبت کامنت بوجود آمد", status: NotificationStatus.Error);

            }

            return Redirect($"/Product/{model.Comment.ProductId}");

        }

        [HttpPost("/AddOrderDetail")]
        public async Task<IActionResult> AddOrderDetai(int productId, int productFeatureId)
        {
            await _db.AddOrderDetail(productId, productFeatureId);
            var model = await _db.GetCartDetail(productId, productFeatureId);

            return PartialView("_ProductCartDetail", model);

        }

        [HttpPost("/RemoveOrderDetail")]
        public async Task<IActionResult> RemoveOrderDetail(int productId, int productFeatureId)
        {
            await _db.RemoveOrderDetail(productId, productFeatureId);
            var model = await _db.GetCartDetail(productId, productFeatureId);

            return PartialView("_ProductCartDetail", model);

        }

        [HttpPost("/ChangeFeature")]
        public async Task<IActionResult> ChangeFeature(int productId, int productFeatureId)
        {
            var model = await _db.ChangeFeature(productId, productFeatureId);
            return PartialView("_ProductCartDetail", model);

        }

        [HttpPost("/LikedProduct")]
        public async Task<IActionResult> LikedProduct(int productId, int productFeatureId)
        {
            await _db.LikeProduct(productId);
            var model = await _db.GetCartDetail(productId, productFeatureId);
            return PartialView("_ProductCartDetail", model);
        }


    }
}
