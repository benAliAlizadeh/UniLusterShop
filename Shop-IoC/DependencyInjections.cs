using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop_Application.Interfaces;
using Shop_Application.Interfaces.Admin;
using Shop_Application.Services;
using Shop_Application.Services.Admin;
using Shop_Data.Data;
using Shop_Data.Repositories;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_IoC
{
    public class DependencyInjections
    {
        public static void Services(IServiceCollection service, IConfiguration configuration)
        {
            #region Add DbContext

            service.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ShopDB")));

            #endregion

            #region Add Repositories
            service.AddScoped<IProductRepository, ProductRepository>();
            service.AddScoped<ICategoryRepository, CategoryRepository>();
            service.AddScoped<ICategoryToProductRepository, CategoryToProductRepository>();
            service.AddScoped<IBrandRepository, BrandRepository>();
            service.AddScoped<IBlogRepository, BlogRepository>();
            service.AddScoped<ITagToBlogRepository, TagToBlogRepository>();
            service.AddScoped<ITagToProductRepository, TagToProductRepository>();
            service.AddScoped<IUserRepository, UserRepository>();
            service.AddScoped<IOrderRepository, OrderRepository>();
            service.AddScoped<ILikedProductToUserRepository, LikedProductToUserRepository>();
            service.AddScoped<IAddressRepository, AddressRepository>();
            service.AddScoped<IDiscountCodeRepository, DiscountCodeRepository>();
            service.AddScoped<IPaymentRepository, PaymentRepository>();
            service.AddScoped<ISocialRepository, SocialRepository>();
            service.AddScoped<IWebInfoRepository, WebInfoRepository>();
            service.AddScoped<IMessageRepository, MessageRepository>();
            service.AddScoped<IQuestionRepository, QuestionRepository>();
            service.AddScoped<INewslettersRepository, NewslettersRepository>();
            service.AddScoped<ICommentRepository, CommentRepository>();
            service.AddScoped<ISellerRepository, SellerRepository>();
            service.AddScoped<IProductFeatureRepository, ProductFeatureRepository>();
            service.AddScoped<IPictureRepository, PictureRepository>();
            service.AddScoped<ITagRepository, TagRepository>();

            #endregion

            #region Add Services
            service.AddScoped<IIndexService, IndexService>();
            service.AddScoped<IProductService, ProductService>();
            service.AddScoped<IAccountService, AccountService>();
            service.AddScoped<ISmsService, SmsService>();
            service.AddScoped<IPaymentService, PaymentService>();
            service.AddScoped<IManageService, ManageService>();
            service.AddScoped<ISellerService, SellerService>();
            service.AddScoped<IEmailSender, EmailSender>();


            service.AddScoped<IAdminWebInfoService, AdminWebInfoService>();
            service.AddScoped<IAdminProductSevice, AdminProductSevice>();
            service.AddScoped<IAdminSocialSevice, AdminSocialSevice>();
            service.AddScoped<IAdminOrderService, AdminOrderService>();
            service.AddScoped<IAdminSellerService, AdminSellerService>();
            service.AddScoped<IAdminUserService, AdminUserService>();


            service.AddScoped<IRecommendationService, RecommendationService>();


            #endregion
        }
    }
}
