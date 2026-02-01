using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Users;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductsViewModel> GetView();
        Task<ProductsViewModel> GetViewBySrearch(string search);
        Task<List<ProductViewModel>> GetProducts(string? SortBy = null, int pageId = 1);
        Task<SearchProductsViewModel> GetSearchProducts(string search, string? SortBy, int pageId);
        Task<ProductsViewModel> GetViewByCategory(int categoryId, string categoryName);
        Task<ProductsViewModel> GetViewBySeller(int sellerId);
        Task<SearchProductsViewModel> GetCategoryProducts(string? SortBy, int pageId, int categoryId, string categoryName);
        Task<SearchProductsViewModel> GetSellerProducts(string? SortBy, int pageId, int sellerId);
        Task<FilterPriceViewModel> GetFilterPriceProducts(int pageId = 1, int categoryId = 0, string? categoryName = null, string? search = null, decimal maxPrice = 0, decimal minPrice = 0);
        Task<int> GetCount();
        Task<ProductDetailViewModel> GetProductDetail(int productId);

        Task AddOrderDetail(int ProductId, int ProductFeatureId);
        Task RemoveOrderDetail(int ProductId, int ProductFeatureId);
        Task FullRemoveOrderDetail(int ProductId, int ProductFeatureId);
        Task<ProductCartDetailViewModel> ChangeFeature(int ProductId, int ProductFeatureId);
        Task LikeProduct(int ProductId);
        Task<ProductCartDetailViewModel> GetCartDetail(int ProductId, int ProductFeatureId);
        Task<List<CartOrderDetailsViewModel>> GetCartOrderDetail();
        Task<CheckoutViewModel> GetCheckout();
        Task<PaymentResViewModel> PaymentReguest(CheckoutPost model);
        Task<Address> AddAddress(Address model);
        Task<bool> PaymentResponse(ReturnToTheAcceptorSiteRes model);
        Task<ReportViewModel> Report(int orderId);
        Task<bool> RecordDiscount(string code);
        Task<List<CartOrderDetailsViewModel>> GetCartOrdersAsync();
        Task AddComment(CommentViewModel model);

        Task<Wishlist> GetWishlist(int userId);
        Task RemoveWishlist(int userId, int productId);

        Task ErrorSavePay(int status);

    }
}
