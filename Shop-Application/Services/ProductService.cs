using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Shop_Application.Interfaces;
using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using Shop_Domain.Services.Notification;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services
{
    public class ProductService : IProductService
    {
        private readonly string _SessionKey = "CartSessein";
        private readonly IProductRepository _productDb;
        private readonly ICategoryRepository _categoryDb;
        private readonly ICategoryToProductRepository _categoryToProDb;
        private readonly ITagToProductRepository _tagToProDb;
        private readonly ILikedProductToUserRepository _likedProductDb;
        private readonly IOrderRepository _ordertDb;
        private readonly IAddressRepository _addressDb;
        private readonly IDiscountCodeRepository _dicountDb;
        private readonly IPaymentService _payment;
        private readonly IUserRepository _user;
        private readonly IPaymentRepository _payRepository;
        private readonly ICommentRepository _com;
        private readonly INotification _notification;
        private readonly IEmailSender _mail;
        private readonly ISmsService _sms;
        private readonly ISellerRepository _SellerDb;
        private readonly HttpContext _httpContext;


        public ProductService(IProductRepository productDb, ICategoryRepository categoryDb, ITagToProductRepository tagToProDb, ICategoryToProductRepository categoryToProDb, ILikedProductToUserRepository likedProductDb, IOrderRepository ordertDb, IAddressRepository addressDb, IDiscountCodeRepository dicountDb, IPaymentService payment, IUserRepository user, IPaymentRepository payRepository, IHttpContextAccessor httpContext, ICommentRepository com, INotification notification, IEmailSender mail, ISmsService sms, ISellerRepository sellerDb)
        {
            _productDb = productDb;
            _categoryDb = categoryDb;
            _tagToProDb = tagToProDb;
            _categoryToProDb = categoryToProDb;
            _likedProductDb = likedProductDb;
            _ordertDb = ordertDb;
            _addressDb = addressDb;
            _dicountDb = dicountDb;
            _payment = payment;
            _user = user;
            _payRepository = payRepository;
            _httpContext = httpContext.HttpContext;
            _com = com;
            _notification = notification;
            _mail = mail;
            _sms = sms;
            _SellerDb = sellerDb;
        }


        public async Task<List<ProductViewModel>> GetProducts(string? SortBy, int pageId)
        {
            int take = 30;
            int skip = (pageId - 1) * take;
            var products = await _productDb.GetAllForViwe();
            if (SortBy == "lowtohigh")
            {
                return products.OrderBy(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else if (SortBy == "hightolow")
            {
                return products.OrderByDescending(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else
            {
                return products.OrderByDescending(x => x.CreatedTime).Skip(skip).Take(take).ToList();
            }
        }

        public async Task<SearchProductsViewModel> GetCategoryProducts(string? SortBy = null, int pageId = 1, int categoryId = 0, string categoryName = null)
        {
            int take = 30;
            int skip = (pageId - 1) * take;
            var products = await _categoryToProDb.GetProductsByCategory(categoryId, categoryName);
            int count = products.Count();
            if (SortBy == "lowtohigh")
            {
                products = products.OrderBy(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else if (SortBy == "hightolow")
            {
                products = products.OrderByDescending(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else
            {
                products = products.OrderByDescending(x => x.CreatedTime).Skip(skip).Take(take).ToList();
            }
            return new()
            {
                Products = products,
                ProductsCount = count
            };
        }

        public async Task<SearchProductsViewModel> GetSellerProducts(string? SortBy = null, int pageId = 1, int sellerId = 0)
        {
            int take = 30;
            int skip = (pageId - 1) * take;
            var products = await _productDb.GetProductsBySeller(sellerId);
            int count = products.Count();
            if (SortBy == "lowtohigh")
            {
                products = products.OrderBy(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else if (SortBy == "hightolow")
            {
                products = products.OrderByDescending(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else
            {
                products = products.OrderByDescending(x => x.CreatedTime).Skip(skip).Take(take).ToList();
            }
            return new()
            {
                Products = products,
                ProductsCount = count
            };
        }

        public async Task<SearchProductsViewModel> GetSearchProducts(string search, string? SortBy, int pageId)
        {
            int take = 30;
            int skip = (pageId - 1) * take;
            var products = await _productDb.GetProductsBySearch(search);
            var proByTag = await _tagToProDb.GetProductsBySearch(search);
            var proByCategory = await _categoryToProDb.GetProductsBySearch(search);
            products.AddRange(proByTag);
            products.AddRange(proByCategory);
            products = products.Distinct().ToList();
            int count = products.Count();
            if (SortBy == "lowtohigh")
            {
                products = products.OrderBy(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else if (SortBy == "hightolow")
            {
                products = products.OrderByDescending(x => x.Price).Skip(skip).Take(take).ToList();
            }
            else
            {
                products = products.OrderByDescending(x => x.CreatedTime).Skip(skip).Take(take).ToList();
            }
            SearchProductsViewModel model = new()
            {
                Products = products,
                ProductsCount = count
            };
            return model;
        }

        public async Task<int> GetCount()
        {
            return await _productDb.GetProductsCount();
        }

        public async Task<ProductsViewModel> GetView()
        {
            var products = await _productDb.GetProducts(1);
            var category = await _categoryDb.GetParentCategoreis();
            var categoryChild = await _categoryDb.GetChildCategoreis();
            ProductsViewModel model = new()
            {
                Categories = category,
                CategoriesChild = categoryChild,
                Products = products
            };
            return model;
        }

        public async Task<ProductsViewModel> GetViewBySrearch(string search)
        {
            var products = await _productDb.GetProductsBySearch(search);
            var proByTag = await _tagToProDb.GetProductsBySearch(search);
            var proByCategory = await _categoryToProDb.GetProductsBySearch(search);
            products.AddRange(proByTag);
            products.AddRange(proByCategory);
            int take = 30;
            int skip = (1 - 1) * take;
            products = products.Distinct().ToList();
            int count = products.Count();
            products = products.Skip(skip).Take(take).OrderByDescending(x => x.CreatedTime).ToList();
            var category = await _categoryDb.GetParentCategoreis();
            var categoryChild = await _categoryDb.GetChildCategoreis();
            ProductsViewModel model = new()
            {
                Categories = category,
                CategoriesChild = categoryChild,
                Products = products,
                ProductCount = count
            };
            return model;
        }

        public async Task<ProductsViewModel> GetViewByCategory(int categoryId, string categoryName)
        {
            var products = await _categoryToProDb.GetProductsByCategory(categoryId, categoryName);
            int take = 30;
            int skip = (1 - 1) * take;
            int count = products.Count();
            products = products.Skip(skip).Take(take).OrderByDescending(x => x.CreatedTime).ToList();
            var category = await _categoryDb.GetParentCategoreis();
            var categoryChild = await _categoryDb.GetChildCategoreis();
            ProductsViewModel model = new()
            {
                Categories = category,
                CategoriesChild = categoryChild,
                Products = products,
                ProductCount = count
            };
            return model;
        }

        public async Task<ProductsViewModel> GetViewBySeller(int sellerId)
        {
            var products = await _productDb.GetProductsBySeller(sellerId);
            int take = 30;
            int skip = (1 - 1) * take;
            int count = products.Count();
            products = products.Skip(skip).Take(take).OrderByDescending(x => x.CreatedTime).ToList();
            var category = await _categoryDb.GetParentCategoreis();
            var categoryChild = await _categoryDb.GetChildCategoreis();
            ProductsViewModel model = new()
            {
                Categories = category,
                CategoriesChild = categoryChild,
                Products = products,
                ProductCount = count
            };
            return model;
        }

        public async Task<FilterPriceViewModel> GetFilterPriceProducts(int pageId = 1, int categoryId = 0, string? categoryName = null, string? search = null, decimal maxPrice = 0, decimal minPrice = 0)
        {
            int take = 30;
            int skip = (pageId - 1) * take;
            List<ProductViewModel> products = new();
            if (!string.IsNullOrEmpty(categoryName))
            {
                products = await _categoryToProDb.GetProductsByCategory(categoryId, categoryName);
            }
            else if (!string.IsNullOrEmpty(search))
            {
                products = await _productDb.GetProductsBySearch(search);
                var proByTag = await _tagToProDb.GetProductsBySearch(search);
                var proByCategory = await _categoryToProDb.GetProductsBySearch(search);
                products.AddRange(proByTag);
                products.AddRange(proByCategory);
                products = products.Distinct().ToList();
            }
            else
            {
                products = await _productDb.GetAllForViwe();
            }
            products = products.Where(c => c.Price >= minPrice && c.Price <= maxPrice).ToList();
            int count = products.Count();
            products = products.OrderByDescending(x => x.CreatedTime).Skip(skip).Take(take).ToList();

            return new()
            {
                Products = products,
                ProductCount = count
            };
        }


        //Detail
        public async Task<ProductDetailViewModel> GetProductDetail(int productId)
        {
            var relateds = await _productDb.GetRelatedProducts(productId);
            var product = await _productDb.GetProductById(productId);
            if (product != null)
            {
                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                    var liked = await _likedProductDb.IsLiked(userId, productId);
                    OrderDetail? orderDetail;
                    var order = await _ordertDb.GetOrder(userId);

                    if (product.HasVariety == "color" || product.HasVariety == "size")
                    {
                        var activeFeature = product.ProductFeatures.FirstOrDefault(c => c.IsActive);

                        if (order == null)
                        {
                            orderDetail = null;
                        }
                        else
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, productId, activeFeature.ProductFeatureId);
                        }


                        return new()
                        {
                            ProductCartDetailViewModel = new()
                            {
                                Product = product,
                                Liked = liked,
                                OrderDetail = orderDetail,
                                ActiveFeature = activeFeature
                            },
                            RelatedProducts = relateds
                        };
                    }
                    else
                    {
                        if (order == null)
                        {
                            orderDetail = null;
                        }
                        else
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, productId, 0);
                        }

                        return new()
                        {
                            ProductCartDetailViewModel = new()
                            {
                                Product = product,
                                Liked = liked,
                                OrderDetail = orderDetail
                            },
                            RelatedProducts = relateds
                        };
                    }

                }
                else
                {
                    //if user dont login
                    List<CartOrderDetailsViewModel> orderDetails = new();
                    var value = _httpContext.Session.GetString(_SessionKey);
                    if (value != null)
                    {
                        orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                    }
                    CartOrderDetailsViewModel orderDetail;
                    OrderDetail detail;

                    if (product.HasVariety == "color" || product.HasVariety == "size")
                    {
                        var activeFeature = product.ProductFeatures.FirstOrDefault(c => c.IsActive);
                        if (value != null && orderDetails.Count > 0)
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == productId && c.ProductFeatureId == activeFeature.ProductFeatureId);

                            if (orderDetail != null)
                            {
                                detail = new()
                                {
                                    Count = orderDetail.Count,
                                    Price = orderDetail.Price,
                                    ProductId = productId,
                                    ProductFeatureId = activeFeature.ProductFeatureId
                                };
                            }
                            else
                            {
                                detail = null;
                            }
                        }
                        else
                        {
                            detail = null;
                        }

                        return new()
                        {
                            ProductCartDetailViewModel = new()
                            {
                                Product = product,
                                ActiveFeature = activeFeature,
                                Liked = null,
                                OrderDetail = detail
                            },
                            RelatedProducts = relateds
                        };

                    }
                    else
                    {
                        if (value != null && orderDetails.Count > 0)
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == productId);
                            if (orderDetail != null)
                            {
                                detail = new()
                                {
                                    Count = orderDetail.Count,
                                    Price = orderDetail.Price,
                                    ProductId = productId
                                };
                            }
                            else
                            {
                                detail = null;
                            }
                        }
                        else
                        {
                            detail = null;
                        }

                        return new()
                        {
                            ProductCartDetailViewModel = new()
                            {
                                Product = product,
                                Liked = null,
                                OrderDetail = detail
                            },
                            RelatedProducts = relateds
                        };
                    }


                }
            }


            throw new DirectoryNotFoundException();

        }

        public async Task AddOrderDetail(int ProductId, int ProductFeatureId)
        {
            var product = await _productDb.GetProductById(ProductId);
            if (product != null)
            {
                decimal price = 0;
                switch (product.Discount)
                {
                    case > 0:
                        {
                            price = product.Price - (product.Price * (product.Discount * (decimal)0.01));
                            break;
                        }
                    default:
                        {
                            price = product.Price;
                            break;
                        }
                }
                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                    var liked = await _likedProductDb.IsLiked(userId, ProductId);

                    var order = await _ordertDb.GetOrder(userId);

                    if (order != null)
                    {
                        OrderDetail orderDetail;
                        if (product.HasVariety == "color" || product.HasVariety == "size")
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, ProductFeatureId);
                            if (orderDetail != null)
                            {
                                orderDetail.Count++;

                                await _ordertDb.SaveChangesAsync();
                            }
                            else
                            {
                                orderDetail = new OrderDetail()
                                {
                                    OrderId = order.OrderId,
                                    ProductId = ProductId,
                                    Price = price,
                                    ProductFeatureId = ProductFeatureId,
                                    Count = 1
                                };
                                await _ordertDb.AddOrderDetail(orderDetail);
                                await _ordertDb.SaveChangesAsync();
                            }
                        }
                        else
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, 0);
                            if (orderDetail != null)
                            {
                                orderDetail.Count++;

                                await _ordertDb.SaveChangesAsync();
                            }
                            else
                            {
                                orderDetail = new OrderDetail()
                                {
                                    OrderId = order.OrderId,
                                    ProductId = ProductId,
                                    Price = price,
                                    Count = 1
                                };
                                await _ordertDb.AddOrderDetail(orderDetail);
                                await _ordertDb.SaveChangesAsync();
                            }
                        }
                    }
                    else
                    {
                        order = new Order()
                        {
                            IsFinaly = false,
                            CreateDate = DateTime.Now,
                            UserId = userId
                        };
                        await _ordertDb.AddAsync(order);
                        await _ordertDb.SaveChangesAsync();

                        OrderDetail orderDetail;
                        if (product.HasVariety == "color" || product.HasVariety == "size")
                        {
                            orderDetail = new OrderDetail()
                            {
                                OrderId = order.OrderId,
                                ProductId = ProductId,
                                Price = price,
                                ProductFeatureId = ProductFeatureId,
                                Count = 1
                            };
                        }
                        else
                        {
                            orderDetail = new OrderDetail()
                            {
                                OrderId = order.OrderId,
                                ProductId = ProductId,
                                Price = price,
                                Count = 1

                            };
                        }

                        await _ordertDb.AddOrderDetail(orderDetail);
                        await _ordertDb.SaveChangesAsync();
                    }

                }
                else
                {
                    //if user dont login
                    List<CartOrderDetailsViewModel> orderDetails = new();
                    var value = _httpContext.Session.GetString(_SessionKey);
                    if (value != null)
                    {
                        orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                        CartOrderDetailsViewModel orderDetail;
                        if (product.HasVariety == "color" || product.HasVariety == "size")
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId && c.ProductFeatureId == ProductFeatureId);
                            if (orderDetail != null)
                            {
                                orderDetail.Count++;
                                _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                            }
                            else
                            {
                                orderDetail = new CartOrderDetailsViewModel()
                                {
                                    ProductId = ProductId,
                                    Price = price,
                                    ProductFeatureId = ProductFeatureId,
                                    Count = 1,
                                    ProductFeatureTitle = product.ProductFeatures.FirstOrDefault(c => c.ProductFeatureId == ProductFeatureId).Title,
                                    ProductName = product.ProductName,
                                    PictureName = product.Pictures.FirstOrDefault().Name
                                };

                                orderDetails.Add(orderDetail);
                                _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                            }
                        }
                        else
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId);
                            if (orderDetail != null)
                            {
                                orderDetail.Count++;
                                _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                            }
                            else
                            {
                                orderDetail = new CartOrderDetailsViewModel()
                                {
                                    ProductId = ProductId,
                                    Price = price,
                                    Count = 1,
                                    ProductName = product.ProductName,
                                    PictureName = product.Pictures.FirstOrDefault().Name
                                };

                                orderDetails.Add(orderDetail);
                                _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                            }
                        }

                    }
                    else
                    {
                        CartOrderDetailsViewModel orderDetail;
                        if (product.HasVariety == "color" || product.HasVariety == "size")
                        {
                            orderDetail = new CartOrderDetailsViewModel()
                            {
                                ProductId = ProductId,
                                Price = price,
                                ProductFeatureId = ProductFeatureId,
                                Count = 1,
                                ProductFeatureTitle = product.ProductFeatures.FirstOrDefault(c => c.ProductFeatureId == ProductFeatureId).Title,
                                ProductName = product.ProductName,
                                PictureName = product.Pictures.FirstOrDefault().Name
                            };

                            orderDetails.Add(orderDetail);
                            _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                        }
                        else
                        {
                            orderDetail = new CartOrderDetailsViewModel()
                            {
                                ProductId = ProductId,
                                Price = price,
                                Count = 1,
                                ProductName = product.ProductName,
                                PictureName = product.Pictures.FirstOrDefault().Name
                            };

                            orderDetails.Add(orderDetail);
                            _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                        }

                    }

                }
            }
            else
            {
                throw new DirectoryNotFoundException();
            }
        }

        public async Task RemoveOrderDetail(int ProductId, int ProductFeatureId)
        {
            var product = await _productDb.GetProductById(ProductId);
            if (product != null)
            {
                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                    var order = await _ordertDb.GetOrder(userId);
                    if (order != null)
                    {
                        OrderDetail orderDetail;
                        if (product.HasVariety == "color" || product.HasVariety == "size")
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, ProductFeatureId);
                            if (orderDetail != null)
                            {
                                if (orderDetail.Count == 1)
                                {
                                    await _ordertDb.RemoveOrderDetail(orderDetail);
                                    await _ordertDb.SaveChangesAsync();

                                }
                                else
                                {
                                    orderDetail.Count--;
                                    await _ordertDb.SaveChangesAsync();

                                }
                            }
                        }
                        else
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, 0);
                            if (orderDetail != null)
                            {
                                if (orderDetail.Count == 1)
                                {
                                    await _ordertDb.RemoveOrderDetail(orderDetail);
                                    await _ordertDb.SaveChangesAsync();
                                }
                                else
                                {
                                    orderDetail.Count--;
                                    await _ordertDb.SaveChangesAsync();

                                }
                            }
                        }
                    }
                }
                else
                {
                    List<CartOrderDetailsViewModel> orderDetails = new();
                    var value = _httpContext.Session.GetString(_SessionKey);
                    if (value != null)
                    {
                        orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                        CartOrderDetailsViewModel orderDetail;
                        if (product.HasVariety == "color" || product.HasVariety == "size")
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId && c.ProductFeatureId == ProductFeatureId);
                            if (orderDetail != null)
                            {
                                if (orderDetail.Count == 1)
                                {
                                    orderDetails.Remove(orderDetail);
                                    _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                                }
                                else
                                {
                                    orderDetail.Count--;
                                    _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));

                                }
                            }
                        }
                        else
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId);
                            if (orderDetail != null)
                            {
                                if (orderDetail.Count == 1)
                                {
                                    orderDetails.Remove(orderDetail);
                                    _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                                }
                                else
                                {
                                    orderDetail.Count--;
                                    _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                                }
                            }
                        }

                    }
                }
            }
            else
            {
                throw new DirectoryNotFoundException();
            }
        }

        public async Task<ProductCartDetailViewModel> ChangeFeature(int ProductId, int ProductFeatureId)
        {
            var product = await _productDb.GetProductById(ProductId);
            if (product != null)
            {
                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                    var liked = await _likedProductDb.IsLiked(userId, ProductId);
                    OrderDetail orderDetail;
                    var order = await _ordertDb.GetOrder(userId);

                    var activeFeature = product.ProductFeatures.FirstOrDefault(c => c.ProductFeatureId == ProductFeatureId && c.IsActive);

                    if (order == null)
                    {
                        orderDetail = null;
                    }
                    else
                    {
                        orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, activeFeature.ProductFeatureId);
                    }


                    return new()
                    {
                        Liked = liked,
                        Product = product,
                        ActiveFeature = activeFeature,
                        OrderDetail = orderDetail,
                    };
                }
                else
                {
                    //if user dont login
                    List<CartOrderDetailsViewModel> orderDetails = new();
                    CartOrderDetailsViewModel orderDetail;
                    OrderDetail detail;
                    var activeFeature = product.ProductFeatures.FirstOrDefault(c => c.ProductFeatureId == ProductFeatureId);

                    var value = _httpContext.Session.GetString(_SessionKey);
                    if (value != null)
                    {
                        orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                        if (orderDetails.Count > 0)
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId && c.ProductFeatureId == activeFeature.ProductFeatureId);
                            if (orderDetail != null)
                            {
                                detail = new OrderDetail()
                                {
                                    ProductId = product.ProductId,
                                    Count = orderDetail.Count,
                                    Price = orderDetail.Price,
                                    ProductFeatureId = orderDetail.ProductFeatureId,
                                };
                            }
                            else
                            {
                                detail = null;
                            }
                        }
                        else
                        {
                            detail = null;
                        }
                    }
                    else
                    {
                        detail = null;
                    }

                    return new()
                    {
                        Liked = null,
                        Product = product,
                        ActiveFeature = activeFeature,
                        OrderDetail = detail
                    };
                }
            }
            throw new DirectoryNotFoundException();
        }

        public async Task LikeProduct(int ProductId)
        {
            var product = await _productDb.GetProductById(ProductId);
            if (product != null)
            {
                int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                var isLike = await _likedProductDb.IsLiked(userId, ProductId);
                if (isLike != null)
                {
                    await _likedProductDb.DeleteAsync(isLike);
                    await _likedProductDb.SaveChangesAsync();
                }
                else
                {
                    LikedProductToUser like = new()
                    {
                        ProductId = ProductId,
                        UserId = userId
                    };
                    await _likedProductDb.AddAsync(like);
                    await _likedProductDb.SaveChangesAsync();
                }

            }
            else
            {
                throw new DirectoryNotFoundException();
            }
        }

        public async Task<ProductCartDetailViewModel> GetCartDetail(int ProductId, int ProductFeatureId)
        {
            var product = await _productDb.GetProductById(ProductId);
            if (product != null)
            {
                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                    var liked = await _likedProductDb.IsLiked(userId, ProductId);
                    OrderDetail orderDetail;
                    var order = await _ordertDb.GetOrder(userId);

                    if (product.HasVariety == "color" || product.HasVariety == "size")
                    {
                        var activeFeature = product.ProductFeatures.FirstOrDefault(c => c.ProductFeatureId == ProductFeatureId && c.IsActive);

                        if (order == null)
                        {
                            orderDetail = null;
                        }
                        else
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, activeFeature.ProductFeatureId);
                        }


                        return new()
                        {
                            Product = product,
                            Liked = liked,
                            OrderDetail = orderDetail,
                            ActiveFeature = activeFeature
                        };
                    }
                    else
                    {
                        if (order == null)
                        {
                            orderDetail = null;
                        }
                        else
                        {
                            orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, 0);
                        }

                        return new()
                        {
                            Product = product,
                            Liked = liked,
                            OrderDetail = orderDetail

                        };
                    }

                }
                else
                {
                    //if user dont login
                    List<CartOrderDetailsViewModel> orderDetails = new();
                    var value = _httpContext.Session.GetString(_SessionKey);
                    if (value != null)
                    {
                        orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                    }
                    CartOrderDetailsViewModel orderDetail;
                    OrderDetail detail;

                    if (product.HasVariety == "color" || product.HasVariety == "size")
                    {
                        var activeFeature = product.ProductFeatures.FirstOrDefault(c => c.ProductFeatureId == ProductFeatureId);
                        if (value != null && orderDetails.Count > 0)
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId && c.ProductFeatureId == activeFeature.ProductFeatureId);

                            if (orderDetail != null)
                            {
                                detail = new()
                                {
                                    Count = orderDetail.Count,
                                    Price = orderDetail.Price,
                                    ProductId = ProductId,
                                    ProductFeatureId = activeFeature.ProductFeatureId
                                };
                            }
                            else
                            {
                                detail = null;
                            }
                        }
                        else
                        {
                            detail = null;
                        }

                        return new()
                        {
                            Product = product,
                            ActiveFeature = activeFeature,
                            Liked = null,
                            OrderDetail = detail
                        };

                    }
                    else
                    {
                        if (value != null && orderDetails.Count > 0)
                        {
                            orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId);
                            if (orderDetail != null)
                            {
                                detail = new()
                                {
                                    Count = orderDetail.Count,
                                    Price = orderDetail.Price,
                                    ProductId = ProductId
                                };
                            }
                            else
                            {
                                detail = null;
                            }
                        }
                        else
                        {
                            detail = null;
                        }

                        return new()
                        {
                            Product = product,
                            Liked = null,
                            OrderDetail = detail
                        };

                    }

                }


            }
            throw new DirectoryNotFoundException();

        }

        public async Task<List<CartOrderDetailsViewModel>> GetCartOrderDetail()
        {
            if (_httpContext.User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                var order = await _ordertDb.GetOrder(userId);
                if (order != null)
                {
                    var orderDetails = await _ordertDb.GetOrderDetail(order.OrderId);
                    return orderDetails;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                List<CartOrderDetailsViewModel> orderDetails = new();
                var value = _httpContext.Session.GetString(_SessionKey);
                if (value != null)
                {
                    orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                    return orderDetails;
                }
                else
                {
                    return null;
                }
            }
        }

        public async Task FullRemoveOrderDetail(int ProductId, int ProductFeatureId)
        {
            if (_httpContext.User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                var order = await _ordertDb.GetOrder(userId);
                if (order != null)
                {
                    OrderDetail orderDetail;
                    if (ProductFeatureId != 0)
                    {
                        orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, ProductFeatureId);
                        if (orderDetail != null)
                        {
                            await _ordertDb.RemoveOrderDetail(orderDetail);
                            await _ordertDb.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        orderDetail = await _ordertDb.GetOrderDetail(order.OrderId, ProductId, 0);
                        if (orderDetail != null)
                        {
                            await _ordertDb.RemoveOrderDetail(orderDetail);
                            await _ordertDb.SaveChangesAsync();
                        }
                    }
                }
            }
            else
            {
                List<CartOrderDetailsViewModel> orderDetails = new();
                var value = _httpContext.Session.GetString(_SessionKey);
                if (value != null)
                {
                    orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                    CartOrderDetailsViewModel orderDetail;
                    if (ProductFeatureId != 0)
                    {
                        orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId && c.ProductFeatureId == ProductFeatureId);
                        if (orderDetail != null)
                        {
                            orderDetails.Remove(orderDetail);
                            _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                        }
                    }
                    else
                    {
                        orderDetail = orderDetails.FirstOrDefault(c => c.ProductId == ProductId);
                        if (orderDetail != null)
                        {
                            orderDetails.Remove(orderDetail);
                            _httpContext.Session.SetString(_SessionKey, JsonConvert.SerializeObject(orderDetails));
                        }
                    }

                }
            }
        }

        public async Task<CheckoutViewModel> GetCheckout()
        {
            if (_httpContext.User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);

                var order = await _ordertDb.GetOrder(userId);
                List<CartOrderDetailsViewModel> orderDetails = new();
                if (order != null)
                {
                    orderDetails = await _ordertDb.GetOrderDetail(order.OrderId);
                }

                var addresses = await _addressDb.GetUserAddresses(userId);

                decimal discountCode = 0;
                if (order.DiscountCodeId != 0)
                {
                    DiscountCode code = await _dicountDb.GetDiscountCodeById(order.DiscountCodeId);
                    discountCode = code.Discount;
                }

                return new()
                {
                    OrderDetails = orderDetails,
                    Addresses = addresses,
                    Discount = discountCode
                };
            }
            else
            {
                List<CartOrderDetailsViewModel> orderDetails = new();
                var value = _httpContext.Session.GetString(_SessionKey);
                if (value != null)
                {
                    orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                }
                return new()
                {
                    OrderDetails = orderDetails
                };
            }
        }

        public async Task<PaymentResViewModel> PaymentReguest(CheckoutPost model)
        {
            try
            {
                int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);


                var user = await _user.FindByIdAsync(userId);
                var order = await _ordertDb.GetOrder(userId);
                var orderDetails = await _ordertDb.GetOrderDetails(order.OrderId);

                decimal amount = 0;
                decimal cost = 0;
                List<int> sellers = new();
                foreach (var item in orderDetails)
                {
                    amount += (item.Price * item.Count);

                    if (!sellers.Any(c => c == item.Product.SellerId))
                    {
                        sellers.Add(item.Product.SellerId);
                    }
                }

                decimal eachCost = 0;
                decimal eachNum = 0;
                foreach (var item in sellers)
                {
                    foreach (var otem in orderDetails)
                    {
                        if (otem.Product.SellerId == item)
                        {
                            eachCost += otem.Product.ShippingCost;
                            eachNum++;
                        }
                    }
                    cost += (eachCost / eachNum);

                    eachNum = 0;
                    eachCost = 0;
                }
                amount += cost;

                if (order.DiscountCodeId != 0)
                {
                    DiscountCode code = await _dicountDb.GetDiscountCodeById(order.DiscountCodeId);
                    amount -= code.Discount;
                }

                amount *= 10;


                PaymentViewModel payment = new()
                {
                    phone = user.PhoneNumber,
                    name = user.FullName,
                    amount = amount.ToString(),
                    order_id = order.OrderId.ToString(),
                    desc = model.Message,
                    callback = _httpContext.Request.Scheme + "://" + _httpContext.Request.Host.Value + "/ReturnPayment"
                };

                var payres = await _payment.Create(payment);

                if (payres.status_code == 201)
                {
                    if (await _payRepository.IsPayExsist(payres.id))
                    {
                        _notification.AddNotify("برو عمتو گول بزن", status: NotificationStatus.Error);
                        await _mail.SendEmailAsync("LusterShop2022@gmail.com", "برو عمتو گول بزن", $"user : {userId}");

                        return new()
                        {
                            link = "",
                            id = "",
                            status_code = 0
                        };
                    }
                    else
                    {
                        order.Message = model.Message;
                        order.AddressId = int.Parse(model.AddressId);
                        await _ordertDb.UpdateAsync(order);
                        await _ordertDb.SaveChangesAsync();

                        PaymentIdpay payment1 = new()
                        {
                            StatusOnSend = TransactionStatus.Waiting,
                            ResId = payres.id,
                            Link = payres.link,
                            Status = payres.status_code,
                            TransactionType = TransactionType.Withdrawal,
                            Amount = amount,
                            CreationDate = DateTime.Now,
                            IsVerify = false,
                            OrderId = order.OrderId,
                            UserId = userId,
                            VerifyDate = DateTime.Now,
                            CardNo = "",
                            HashedCardNo = "",
                            PayDate = DateTime.Now,
                            ReportTrackId = "",
                            ReportAmount = 0
                        };

                        var pay = await _payRepository.AddAsync(payment1);
                        await _payRepository.SaveChangesAsync();

                        order.Status = OrderStatus.Sending;
                        await _ordertDb.UpdateAsync(order);
                        await _ordertDb.SaveChangesAsync();

                        await _mail.SendEmailAsync("LusterShop2022@gmail.com", "ارسال موفق به درگاه", $"201, user : {userId} {user.FullName} , order : {order.OrderId} , pay : {pay.PaymentIdPayId}");

                        return new()
                        {
                            link = payres.link,
                            id = payres.id,
                            status_code = payres.status_code
                        };
                    }
                }

                PaymentIdpay payment2 = new()
                {
                    UserId = userId,
                    VerifyDate = DateTime.Now,
                    StatusOnSend = TransactionStatus.Unsuccessful,
                    ErrorCode = payres.error_code,
                    ErrorMessage = payres.error_message,
                    Status = payres.status_code,
                    TransactionType = TransactionType.Withdrawal,
                    Amount = amount,
                    CreationDate = DateTime.Now,
                    IsVerify = false,
                    OrderId = order.OrderId,
                    CardNo = "",
                    HashedCardNo = "",
                    PayDate = DateTime.Now,
                    ReportTrackId = "",
                    ReportAmount = 0
                };

                var pay2 = await _payRepository.AddAsync(payment2);
                await _payRepository.SaveChangesAsync();

                await _mail.SendEmailAsync("LusterShop2022@gmail.com", "ارسال ناموفق به درگاه", $"error, user : {userId} {user.FullName} , order : {order.OrderId} , pay : {pay2.PaymentIdPayId}");

                return new()
                {
                    status_code = payres.status_code,
                    error_code = payres.error_code,
                    error_message = payres.error_message
                };
            }
            catch (Exception)
            {
                throw;
            }

        }

        public async Task<Address> AddAddress(Address model)
        {
            var address = await _addressDb.AddAsync(model);
            await _addressDb.SaveChangesAsync();

            return address;
        }

        public async Task<bool> PaymentResponse(ReturnToTheAcceptorSiteRes model)
        {
            var order = await _ordertDb.FindByIdAsync(int.Parse(model.order_id));
            int userId = order.UserId;
            var user = await _user.FindByIdAsync(userId);

            if (await _payRepository.IsPayExsist(trackId: model.track_id))
            {
                _notification.AddNotify("برو عمتو گول بزن", status: NotificationStatus.Error);
                await _mail.SendEmailAsync("LusterShop2022@gmail.com", "برو عمتو گول بزن", $"step2, user : {userId}");

                return false;
            }
            else
            {
                var pay = await _payRepository.GetPaymentByOrderId(order.OrderId);

                pay.StatusOnSend = TransactionStatus.Successfully;
                pay.Status = model.status;
                pay.TrackId = model.track_id;

                pay.HashedCardNo = model.hashed_card_no;
                pay.CardNo = model.card_no;
                pay.PayDate = model.date;
                pay.UserId = userId;


                await _payRepository.UpdateAsync(pay);
                await _payRepository.SaveChangesAsync();

                SendVerifyRequest request = new()
                {
                    id = pay.ResId,
                    order_id = pay.OrderId.ToString()
                };
                ConfirmTheTransactionResVm verify = await _payment.Verify(request);

                if (verify.ResErrorViewModel != null)
                {
                    await _mail.SendEmailAsync("LusterShop2022@gmail.com", "VerifyError", $"----{verify.ResErrorViewModel.error_code}, {verify.ResErrorViewModel.error_message}----");

                    pay.StatusOnSend = TransactionStatus.Unsuccessful;
                    pay.ErrorCode = verify.ResErrorViewModel.error_code;
                    pay.ErrorMessage = verify.ResErrorViewModel.error_message;
                    pay.PayDate = UnixTimeStampToDateTime(int.Parse(verify.ConfirmTheTransactionRes.payment.date));


                    await _payRepository.UpdateAsync(pay);
                    await _payRepository.SaveChangesAsync();

                    await _mail.SendEmailAsync("LusterShop2022@gmail.com", "تایید ناموفق پرداخت", $"error, user : {userId} , order : {order.OrderId} , pay : {pay.PaymentIdPayId}");

                    order.Status = OrderStatus.Canceled;
                    order.IsFinaly = true;
                    await _ordertDb.UpdateAsync(order);
                    await _ordertDb.SaveChangesAsync();

                    await _sms.SendMessage($"{user.FullName} عزیز با عرض پوزش سفارش {order.OrderId} تایید نشد" +
                        $"، اگر پولی از حسابتان کسر شده طی 24 ساعته آینده به حسابتان بازمیگردد" +
                        $"\n gal-apar.ir", user.PhoneNumber);

                    return false;
                }
                await _mail.SendEmailAsync("LusterShop2022@gmail.com", "VerifySuccese", $"order id: {verify.ConfirmTheTransactionRes.order_id}, status: {verify.ConfirmTheTransactionRes.status}, money: {verify.ConfirmTheTransactionRes.amount}----");

                pay.StatusOnSend = TransactionStatus.Successfully;
                pay.IsVerify = true;
                pay.CreationDate = UnixTimeStampToDateTime(double.Parse(verify.ConfirmTheTransactionRes.date));
                pay.VerifyDate = UnixTimeStampToDateTime(double.Parse(verify.ConfirmTheTransactionRes.verify.date));
                pay.PayDate = UnixTimeStampToDateTime(double.Parse(verify.ConfirmTheTransactionRes.payment.date));
                pay.Status = 200;

                pay.ReportTrackId = verify.ConfirmTheTransactionRes.payment.track_id;
                pay.ReportAmount = int.Parse(verify.ConfirmTheTransactionRes.payment.amount) / 10;


                await _payRepository.UpdateAsync(pay);
                await _payRepository.SaveChangesAsync();

                order.IsFinaly = true;
                order.Status = OrderStatus.Sending;
                await _ordertDb.UpdateAsync(order);
                await _ordertDb.SaveChangesAsync();

                await _mail.SendEmailAsync("LusterShop2022@gmail.com", "تایید موفق پرداخت", $"error, user : {userId} , order : {order.OrderId} , pay : {pay.PaymentIdPayId} , report Tarck : {pay.ReportTrackId}");
                await _sms.SendMessage($"{user.FullName} عزیز شمارش شما با شماره {order.OrderId} با موفقیت ثبت شد" +
                    $"\n gal-apar.ir", user.PhoneNumber);

                return true;

            }
        }
        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }
        public async Task<ReportViewModel> Report(int orderId)
        {
            var order = await _ordertDb.FindByIdAsync(orderId);
            var orderDetails = await _ordertDb.GetOrderDetail(order.OrderId);
            var add = await _addressDb.FindByIdAsync(order.AddressId);
            var pay = await _payRepository.GetPaymentByOrderId(order.OrderId);
            var user = await _user.FindByIdAsync(order.UserId);

            decimal allPrice = 0;
            decimal cost = 0;
            List<int> sellers = new();
            List<ReportProdutViewModel> produtList = new List<ReportProdutViewModel>();
            orderDetails.ForEach(c =>
            {
                allPrice += c.TotalPrice;
                produtList.Add(new()
                {
                    ProductName = c.ProductName,
                    Count = c.Count,
                    Price = c.TotalPrice.ToString("#,0"),
                    ProductId = c.ProductId
                });

                if (!sellers.Any(x => x == c.SellerId))
                {
                    sellers.Add(c.SellerId);
                }
            });

            decimal eachCost = 0;
            decimal eachNum = 0;

            string seller = "";
            foreach (var item in sellers)
            {
                var s = await _SellerDb.FindByIdAsync(item);
                seller += $"{s.StoreName} ، ";

                foreach (var otem in orderDetails)
                {
                    if (otem.SellerId == item)
                    {
                        eachCost += otem.ShippingCost;
                        eachNum++;
                    }
                }
                cost += (eachCost / eachNum);

                eachNum = 0;
                eachCost = 0;
            }

            decimal discont = 0;
            if (order.DiscountCodeId != 0)
            {
                var dis = await _dicountDb.FindByIdAsync(order.DiscountCodeId);
                discont = dis.Discount;
            }

            ReportDetailViewModel reportDetail = new()
            {
                Address = $"{add.Ostan} ، {add.City} ، {add.Postal} ، {add.No} ، {add.Unit} ، کدپستی: {add.PostCode}",
                DateTime = pay.CreationDate,
                OrderId = orderId,
                AllPrice = allPrice.ToString("#,0"),
                FullPrice = (allPrice - discont + cost).ToString("#,0"),
                Description = order.Message,
                Discont = discont.ToString("#,0"),
                FullName = user.FullName,
                Number = user.PhoneNumber,
                Receiver = $"{add.ReceiverFullName}: {add.PhoneNumber}",
                Seler = seller,
                TrackId = pay.ReportTrackId ?? ""
            };

            return new()
            {
                ReportProduts = produtList,
                ReportDetail = reportDetail,
            };
        }

        public async Task<bool> RecordDiscount(string code)
        {
            int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);

            var dis = await _dicountDb.GetDiscountCodeByCode(code, userId);
            if (dis != null)
            {
                var order = await _ordertDb.GetOrder(userId);

                order.DiscountCodeId = dis.DiscountCodeId;
                await _ordertDb.UpdateAsync(order);
                await _ordertDb.SaveChangesAsync();

                dis.IsActive = false;
                await _dicountDb.UpdateAsync(dis);
                await _dicountDb.SaveChangesAsync();

                return true;
            }
            return false;
        }

        public async Task<List<CartOrderDetailsViewModel>> GetCartOrdersAsync()
        {
            if (_httpContext.User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);

                var order = await _ordertDb.GetOrder(userId);
                List<CartOrderDetailsViewModel> orderDetails = new();
                if (order != null)
                    orderDetails = await _ordertDb.GetOrderDetail(order.OrderId);
                return orderDetails;
            }
            else
            {
                List<CartOrderDetailsViewModel> orderDetails = new();
                var value = _httpContext.Session.GetString(_SessionKey);
                orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                return orderDetails;
            }
        }

        public async Task AddComment(CommentViewModel model)
        {
            Comment comment = new()
            {
                CommentBody = model.CommentBody,
                ProductId = model.ProductId,
                CreatedDate = DateTime.Now,
                Score = 1,
                SeenByAdmin = false,
                UserId = int.Parse(_httpContext.User.FindFirst("UserId").Value)
            };

            await _com.AddAsync(comment);
            await _com.SaveChangesAsync();
        }

        public async Task<Wishlist> GetWishlist(int userId)
        {
            User user = new();
            List<WishlistViewModel> wishlist = new();
            bool isS = false;
            string name = "";

            if (userId != 0)
            {
                user = await _user.FindByIdAsync(userId);
                if (user != null)
                {
                    name = user.FullName;
                    userId = user.UserId;
                }

                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    int id = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                    if (id == userId)
                        isS = true;
                }
                wishlist = await _likedProductDb.GetLikes(userId);
            }
            else
            {
                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                    name = _httpContext.User.Identity.Name;
                    isS = true;

                    wishlist = await _likedProductDb.GetLikes(userId);
                }
            }

            return new()
            {
                UserId = userId,
                FullName = name,
                IsUserSelf = isS,
                Wishlists = wishlist
            };
        }

        public async Task RemoveWishlist(int userId, int productId)
        {
            LikedProductToUser user = new()
            {
                UserId = userId,
                ProductId = productId
            };

            await _likedProductDb.DeleteAsync(user);
            await _likedProductDb.SaveChangesAsync();
        }

        public async Task ErrorSavePay(int status)
        {
            int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);

            var order = await _ordertDb.GetOrder(userId);

            var pay = await _payRepository.GetPaymentByOrderId(order.OrderId);

            pay.StatusOnSend = TransactionStatus.Waiting;
            pay.Status = status;

            await _payRepository.UpdateAsync(pay);
            await _payRepository.SaveChangesAsync();
        }
    }
}
