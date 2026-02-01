using Microsoft.AspNetCore.Http;
using Shop_Application.Interfaces;
using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Public;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services
{
    public class IndexService : IIndexService
    {
        private readonly HttpContext _httpContext;
        private readonly IProductRepository _productDb;
        private readonly ICategoryRepository _categoryDb;
        private readonly IBrandRepository _brandDb;
        private readonly IBlogRepository _BlogDb;
        private readonly ISocialRepository _SocialDb;
        private readonly IWebInfoRepository _WebDb;
        private readonly IMessageRepository _msgDb;
        private readonly IProductService _proDb;
        private readonly IUserRepository _userDb;
        private readonly IQuestionRepository _quesDb;
        private readonly INewslettersRepository _newDb;
        public IndexService(IHttpContextAccessor httpContext, IProductRepository productDb, ICategoryRepository categoryDb, IBrandRepository brandDb, IBlogRepository BlogDb, ISocialRepository socialDb, IWebInfoRepository webDb, IMessageRepository msgDb, IProductService proDb, IUserRepository userDb, IQuestionRepository quesDb, INewslettersRepository newDb)
        {
            _httpContext = httpContext.HttpContext;
            _productDb = productDb;
            _categoryDb = categoryDb;
            _brandDb = brandDb;
            _BlogDb = BlogDb;
            _SocialDb = socialDb;
            _WebDb = webDb;
            _msgDb = msgDb;
            _proDb = proDb;
            _userDb = userDb;
            _quesDb = quesDb;
            _newDb = newDb;
        }

        public async Task<IEnumerable<Brand>> GetBrands() => await _brandDb.GetAllAsync();

        public async Task<IEnumerable<Category>> GetCategories() => await _categoryDb.GetParentCategoreis();

        public async Task<IEnumerable<ProductViewModel>> GetProducts() => await _productDb.GetAllForViwe();

        public async Task<IndexViewModel> GetIndexData()
        {
            var products = await GetProducts();
            IndexViewModel model = new()
            {
                LastedProducts = products.OrderBy(p => p.CreatedTime),
                ProductsWithDiscount = products.Where(c => c.Discount > 0),
                Brands = await GetBrands(),
                Categories = await GetCategories(),
                Blogs = await _BlogDb.GetLatelyBlogs()
            };
            return model;
        }

        public async Task<IEnumerable<Social>> GetSocials() => await _SocialDb.GetAllAsync();
        public async Task<ContactUsViewModel> GetContactUs() => new() { WebInfo = await GetWebInfo() };


        public async Task<bool> AddMessage(MessageViewModel model)
        {
            try
            {
                int userId = 0;
                if (_httpContext.User.Identity.IsAuthenticated)
                {
                    userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
                }
                Message message = new()
                {
                    Email = model.Email,
                    Name = model.Name,
                    Text = model.Text,
                    Title = model.Title,
                    UserId = userId
                };

                await _msgDb.AddAsync(message);
                await _msgDb.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<AboutUsViewModel> GetAboutUs() => new()
        {
            Info = await GetWebInfo(),
            Brands = await GetBrands(),
            ProductCount = await _proDb.GetCount(),
            BlogCount = await GetBlogCount(),
            SelerCount = await GetSelerCount(),
            UserCount = await GetUserCount(),
            Questions = await _quesDb.GetAllAsync()
        };

        public async Task<WebInfo> GetWebInfo() => await _WebDb.GetWebInfo();
        public async Task<int> GetBlogCount() => await _BlogDb.GetCount();
        public async Task<int> GetUserCount() => await _userDb.GetCount();
        public async Task<int> GetSelerCount() => await _userDb.GetSellerCount();

        public async Task<CategoreisViewModel> GetCategoreis() => new()
        {
            Categories = await _categoryDb.GetParentCategoreis(),
            CategoriesChild = await _categoryDb.GetChildCategoreis(),
        };

        public async Task<string> GetPhone()
        {
            var model = await GetWebInfo();
            return model.PhoneNumber;
        }
        public async Task<string> GetEmail()
        {
            var model = await GetWebInfo();
            return model.Email;
        }

        public async Task AddEmail(string email)
        {
            await _newDb.AddAsync(new() { Email = email });
            await _newDb.SaveChangesAsync();
        }
        public async Task<bool> EmailExist(string email) => await _newDb.ExistAsync(email);
    }
}
