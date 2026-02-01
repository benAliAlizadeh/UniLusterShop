using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Shop_Application.Interfaces;
using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Seller;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services
{
    public class SellerService : ISellerService
    {
        private readonly HttpContext _httpContext;
        private readonly IUserRepository _userDb;
        private readonly IProductService _pro;
        private readonly ISellerRepository _selDb;
        private readonly ISmsService _smsDb;
        private readonly IProductRepository _proDb;
        private readonly IProductFeatureRepository _pfDb;
        private readonly IPictureRepository _picDb;
        private readonly IEmailSender _mail;
        public SellerService(IHttpContextAccessor httpContext, IUserRepository userDb, IOrderRepository orderDb, IPaymentRepository payDb, IProductService pro, ISellerRepository selDb, ISmsService smsDb, IProductRepository proDb, IProductFeatureRepository pfDb, IPictureRepository picDb, IEmailSender mail)
        {
            _httpContext = httpContext.HttpContext;
            _userDb = userDb;
            _pro = pro;
            _selDb = selDb;
            _smsDb = smsDb;
            _proDb = proDb;
            _pfDb = pfDb;
            _picDb = picDb;
            _mail = mail;
        }

        public async Task CreateProduct(CreateProductViewModel model, string[]? color)
        {
            int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
            var seller = await _selDb.GetByUserId(userId);

            string has = "";
            if (model.IsHasColor)
            {
                has = "color";
            }
            else if (model.IsHasSize)
            {
                has = "size";
            }

            Product product = new()
            {
                SellerId = seller.SellerId,
                CreatedTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                IsActive = false,
                ProductName = model.ProductName,
                Description = model.Description,
                ShortDescription = model.ShortDescription,
                Made = model.Made,
                ShippingCost = (model.ShippingCost != null) ? (decimal)model.ShippingCost : 0,
                PageTitle = model.ProductName,
                Price = model.Price,
                Discount = (model.Discount != null) ? (int)model.Discount : 0,
                QuantityInStock = model.QuantityInStock,
                HasVariety = has,
            };

            var pro = await _proDb.AddAsync(product);
            await _proDb.SaveChangesAsync();

            if (model.IsHasColor)
            {
                foreach (var item in color)
                {
                    var p = await _pfDb.GetFeatureAsync(product.ProductId, item);
                    if (p == null)
                    {
                        ProductFeature pf = new()
                        {
                            IsActive = true,
                            ProductId = pro.ProductId,
                            Value = item,
                            Title = item
                        };
                        await _pfDb.AddAsync(pf);
                        await _pfDb.SaveChangesAsync();
                    }
                }
            }
            else if (model.IsHasSize)
            {
                string[] sizes = model.Size.Split(',');
                foreach (string size in sizes)
                {
                    var p = await _pfDb.GetFeatureAsync(product.ProductId, size);
                    if (p == null)
                    {
                        ProductFeature pf = new()
                        {
                            IsActive = true,
                            ProductId = pro.ProductId,
                            Value = size,
                            Title = size
                        };
                        await _pfDb.AddAsync(pf);
                        await _pfDb.SaveChangesAsync();
                    }
                }
            }

            if (model.PictureOne?.Length > 0)
            {
                string imageName = $"{model.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureOne.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureOne.CopyTo(stream);
                }
                Picture pic = new()
                {
                    Name = imageName,
                    Alt = model.ProductName,
                    ProductId = pro.ProductId,
                    PositionId = 1
                };
                await _picDb.AddAsync(pic);
                await _picDb.SaveChangesAsync();
            }
            if (model.PictureTwo?.Length > 0)
            {
                string imageName = $"{model.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureTwo.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureTwo.CopyTo(stream);
                }
                Picture pic = new()
                {
                    Name = imageName,
                    Alt = model.ProductName,
                    ProductId = pro.ProductId,
                    PositionId = 2
                };
                await _picDb.AddAsync(pic);
                await _picDb.SaveChangesAsync();
            }
            if (model.PictureThree?.Length > 0)
            {
                string imageName = $"{model.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureThree.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureThree.CopyTo(stream);
                }
                Picture pic = new()
                {
                    Name = imageName,
                    Alt = model.ProductName,
                    ProductId = pro.ProductId,
                    PositionId = 3
                };
                await _picDb.AddAsync(pic);
                await _picDb.SaveChangesAsync();
            }
            if (model.PictureFour?.Length > 0)
            {
                string imageName = $"{model.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureFour.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureFour.CopyTo(stream);
                }
                Picture pic = new()
                {
                    Name = imageName,
                    Alt = model.ProductName,
                    ProductId = pro.ProductId,
                    PositionId = 4
                };
                await _picDb.AddAsync(pic);
                await _picDb.SaveChangesAsync();
            }

            await _mail.SendEmailAsync("LusterShop2022@gmail.com", "محصول جدید", $"seller: {seller.SellerId}, product: {pro.ProductId}, {model}", true);
        }

        public async Task EditProduct(EditProductViewModel model)
        {
            var product = await _proDb.GetProductById(model.ProductId);
            var seller = await _selDb.GetByUserId(int.Parse(_httpContext.User.FindFirst("UserId").Value));
            if (product.SellerId != seller.SellerId)
            {
                throw new Exception();
            }
            product.UpdateTime = DateTime.Now;
            product.ShippingCost = (model.ShippingCost != null) ? (decimal)model.ShippingCost : 0;
            product.Price = model.Price;
            product.QuantityInStock = model.QuantityInStock;
            product.Made = model.Made;
            product.Discount = (model.Discount != null) ? (int)model.Discount : 0;

            await _proDb.UpdateAsync(product);
            await _proDb.SaveChangesAsync();

            if (product.HasVariety == "color")
            {
                List<ProductFeature> pfs = await _pfDb.GetFeaturesAsync(product.ProductId);
                foreach (var item in model.colors)
                {
                    var pf = await _pfDb.GetFeatureAsync(product.ProductId, item);
                    if (pf == null)
                    {
                        ProductFeature p = new()
                        {
                            IsActive = true,
                            ProductId = product.ProductId,
                            Value = item,
                            Title = item
                        };
                        await _pfDb.AddAsync(p);
                        await _pfDb.SaveChangesAsync();
                    }
                    pfs.Remove(pf);
                }

                pfs.ForEach(async c =>
                {
                    c.IsActive = false;
                    await _pfDb.UpdateAsync(c);
                    await _pfDb.SaveChangesAsync();
                });

            }
            else if (product.HasVariety == "size")
            {
                List<ProductFeature> pfs = await _pfDb.GetFeaturesAsync(product.ProductId);
                string[] sizes = model.Size.Split(',');
                foreach (var item in sizes)
                {
                    var pf = await _pfDb.GetFeatureAsync(product.ProductId, item);
                    if (pf == null)
                    {
                        ProductFeature p = new()
                        {
                            IsActive = true,
                            ProductId = product.ProductId,
                            Value = item,
                            Title = item
                        };
                        await _pfDb.AddAsync(p);
                        await _pfDb.SaveChangesAsync();
                    }
                    else
                    {
                        pfs.Remove(pf);
                    }
                }

                foreach (var item in pfs)
                {
                    item.IsActive = false;
                    await _pfDb.UpdateAsync(item);
                    await _pfDb.SaveChangesAsync();
                };
            }


            if (model.PictureOne?.Length > 0)
            {
                string imageName = $"{product.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureOne.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureOne.CopyTo(stream);
                }

                var picture = await _picDb.FindByPositionId(product.ProductId, 1);
                if (picture != null)
                {
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(),
                   "wwwroot",
                   "ProductImag",
                   picture.Name);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    picture.Name = imageName;
                    await _picDb.UpdateAsync(picture);
                    await _picDb.SaveChangesAsync();
                }
                else
                {
                    Picture pic = new()
                    {
                        Name = imageName,
                        Alt = product.ProductName,
                        ProductId = product.ProductId,
                        PositionId = 1
                    };
                    await _picDb.AddAsync(pic);
                    await _picDb.SaveChangesAsync();
                }
            }
            if (model.PictureTwo?.Length > 0)
            {
                string imageName = $"{product.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureTwo.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureTwo.CopyTo(stream);
                }

                var picture = await _picDb.FindByPositionId(product.ProductId, 2);
                if (picture != null)
                {
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(),
                   "wwwroot",
                   "ProductImag",
                   picture.Name);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    picture.Name = imageName;
                    await _picDb.UpdateAsync(picture);
                    await _picDb.SaveChangesAsync();
                }
                else
                {
                    Picture pic = new()
                    {
                        Name = imageName,
                        Alt = product.ProductName,
                        ProductId = product.ProductId,
                        PositionId = 2
                    };
                    await _picDb.AddAsync(pic);
                    await _picDb.SaveChangesAsync();
                }
            }
            if (model.PictureThree?.Length > 0)
            {
                string imageName = $"{product.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureThree.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureThree.CopyTo(stream);
                }

                var picture = await _picDb.FindByPositionId(product.ProductId, 3);
                if (picture != null)
                {
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(),
                   "wwwroot",
                   "ProductImag",
                   picture.Name);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    picture.Name = imageName;
                    await _picDb.UpdateAsync(picture);
                    await _picDb.SaveChangesAsync();
                }
                else
                {
                    Picture pic = new()
                    {
                        Name = imageName,
                        Alt = product.ProductName,
                        ProductId = product.ProductId,
                        PositionId = 3
                    };
                    await _picDb.AddAsync(pic);
                    await _picDb.SaveChangesAsync();
                }
            }
            if (model.PictureFour?.Length > 0)
            {
                string imageName = $"{product.ProductName}" + Guid.NewGuid() + Path.GetExtension(model.PictureFour.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ProductImag",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.PictureFour.CopyTo(stream);
                }

                var picture = await _picDb.FindByPositionId(product.ProductId, 4);
                if (picture != null)
                {
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(),
                   "wwwroot",
                   "ProductImag",
                   picture.Name);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    picture.Name = imageName;
                    await _picDb.UpdateAsync(picture);
                    await _picDb.SaveChangesAsync();
                }
                else
                {
                    Picture pic = new()
                    {
                        Name = imageName,
                        Alt = product.ProductName,
                        ProductId = product.ProductId,
                        PositionId = 4
                    };
                    await _picDb.AddAsync(pic);
                    await _picDb.SaveChangesAsync();
                }
            }

            await _mail.SendEmailAsync("LusterShop2022@gmail.com", "ادیت محصول", $"seller: {seller}, product: {product.ProductId}", true);

        }

        public async Task<EditProductViewModel> GetEditProduct(int id)
        {
            var product = await _proDb.GetProductById(id);

            var seller = await _selDb.GetByUserId(int.Parse(_httpContext.User.FindFirst("UserId").Value));
            if (product.SellerId != seller.SellerId)
            {
                throw new Exception();
            }

            EditProductViewModel model = new()
            {
                Description = product.Description,
                Discount = product.Discount,
                HasVariety = product.HasVariety,
                Made = product.Made,
                Price = product.Price,
                ProductId = product.ProductId,
                ShortDescription = product.ShortDescription,
                ShippingCost = product.ShippingCost,
                QuantityInStock = product.QuantityInStock,
                ProductName = product.ProductName
            };

            List<string> colors = new();
            if (product.HasVariety == "color")
            {
                foreach (var item in product.ProductFeatures.Where(c => c.IsActive))
                {
                    colors.Add(item.Value);
                }
                model.colors = colors.ToArray();
            }
            else if (product.HasVariety == "size")
            {
                foreach (var item in product.ProductFeatures.Where(c => c.IsActive))
                {
                    model.Size += item.Value + ",";
                }
            }

            foreach (var item in product.Pictures)
            {
                switch (item.PositionId)
                {
                    case 1:
                        model.Picture1 = item.Name;
                        break;
                    case 2:
                        model.Picture2 = item.Name;
                        break;
                    case 3:
                        model.Picture3 = item.Name;
                        break;
                    case 4:
                        model.Picture4 = item.Name;
                        break;
                }
            }

            return model;
        }



        public async Task<Seller> GetSeller()
        {
            return await _selDb.GetByUserId(int.Parse(_httpContext.User.FindFirst("UserId").Value));
        }

        public async Task SellerRegister(SelerViewModel model)
        {
            int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
            Seller seller = new()
            {
                ContractEndDate = DateTime.Now,
                ContractStartDate = DateTime.Now,
                StoreCreatedTime = DateTime.Now,
                IsActive = false,
                NationalCode = model.NationalCode,
                StoreAddress = model.StoreAddress,
                StoreDescription = model.StoreDescription,
                StoreName = model.StoreName,
                UserId = userId,
                ContractNumber = "",
                ShabaNumber = model.ShabaNumber
            };

            string imageName = $"{model.StoreName}" + Guid.NewGuid() + Path.GetExtension(model.ContractBirthCertificate.FileName);
            string path = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot",
                "SellerDoc",
                imageName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                model.ContractBirthCertificate.CopyTo(stream);
            }
            seller.ContractBirthCertificate = imageName;

            string imageName2 = $"{model.StoreName}" + Guid.NewGuid() + Path.GetExtension(model.ContractNationalCard.FileName);
            string path2 = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot",
                "SellerDoc",
                imageName2);
            using (var stream2 = new FileStream(path2, FileMode.Create))
            {
                model.ContractNationalCard.CopyTo(stream2);
            }
            seller.ContractNationalCard = imageName2;

            await _selDb.AddAsync(seller);
            await _selDb.SaveChangesAsync();

            //var user = await _userDb.FindByIdAsync(userId);
            //user.RoleId = (int)RoleEnum.Seller;

            //await _userDb.UpdateAsync(user);
            //await _userDb.SaveChangesAsync();

            //await _httpContext.SignOutAsync();

            string phone = _httpContext.User.FindFirst("PhoneNumber").Value;
            string msg = _httpContext.User.Identity.Name + " عزیز " +
                "درخاست فروشندگی شما ثبت شد و در انتظار تایید ادمین میباشد" +
                "نتیجه از  طریق sms برای شما ارسال خواهد شد";

            await _smsDb.SendMessage(msg, phone);

            await _mail.SendEmailAsync("LusterShop2022@gmail.com", "درخواست فروشندگی", $"user: {userId}", true);
        }
    }
}
