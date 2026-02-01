using Microsoft.AspNetCore.Http;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Product;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services.Admin
{
    public class AdminProductSevice : IAdminProductSevice
    {
        private readonly HttpContext _httpContext;
        private readonly IProductRepository _productDb;
        private readonly ICategoryRepository _category;
        private readonly IProductFeatureRepository _pfDb;
        private readonly IPictureRepository _picDb;
        private readonly ITagToProductRepository _tagToProDb;
        private readonly ICategoryToProductRepository _catToProDb;
        private readonly ITagRepository _tagDb;

        public AdminProductSevice(IHttpContextAccessor httpContext, IProductRepository productDb, ICategoryRepository categoryDb, IProductFeatureRepository pfDb, IPictureRepository picDb, ITagToProductRepository tagToProDb, ICategoryToProductRepository catToProDb, ITagRepository tagDb)
        {
            _httpContext = httpContext.HttpContext;
            _productDb = productDb;
            _category = categoryDb;
            _pfDb = pfDb;
            _picDb = picDb;
            _tagToProDb = tagToProDb;
            _catToProDb = catToProDb;
            _tagDb = tagDb;
        }

        public async Task<AdminProductViewModel> GetProduct(int id)
        {
            var product = await _productDb.GetProductById(id);

            AdminProductViewModel model = new()
            {
                ShippingCost = product.ShippingCost,
                SellerId = product.SellerId,
                ShortDescription = product.ShortDescription,
                QuantityInStock = product.QuantityInStock,
                Price = product.Price,
                Description = product.Description,
                Discount = product.Discount,
                HasVariety = product.HasVariety,
                Made = product.Made,
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                PageTitle = product.PageTitle,
                IsActive = product.IsActive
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

            foreach (var item in product.TagToProducts)
            {
                model.Tags += item.Tag.Name + ",";
            }

            List<int> cats = new();
            foreach (var item in product.CategoryToProducts)
            {
                cats.Add(item.CategoryId);
            }
            model.SelectedCategories = cats.ToArray();

            var catrgoreis = await _category.GetAllAsync();
            model.Categories = catrgoreis.ToList();

            return model;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _productDb.GetProducts();
        }

        public async Task EditProduct(AdminProductViewModel model)
        {
            var product = await _productDb.GetProductById(model.ProductId);
            product.UpdateTime = DateTime.Now;
            product.ShippingCost = (model.ShippingCost != null) ? (decimal)model.ShippingCost : 0;
            product.Price = model.Price;
            product.QuantityInStock = model.QuantityInStock;
            product.Made = model.Made;
            product.Discount = (model.Discount != null) ? (int)model.Discount : 0;
            product.ProductName = model.ProductName;
            product.PageTitle = model.PageTitle;
            product.Description = model.Description;
            product.ShortDescription = model.ShortDescription;
            product.HasVariety = model.HasVariety;

            await _productDb.UpdateAsync(product);
            await _productDb.SaveChangesAsync();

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

            await _tagToProDb.DeleteProductTags(product.ProductId);
            string[] tags = model.Tags.Split(',');
            foreach (var item in tags)
            {
                var tag = await _tagDb.AddAsync(new()
                {
                    Name = item
                });
                await _tagDb.SaveChangesAsync();

                await _tagToProDb.AddAsync(new()
                {
                    ProductId = product.ProductId,
                    TagId = tag.TagId
                });
                await _tagToProDb.SaveChangesAsync();
            }

            await _catToProDb.DeleteProductCats(product.ProductId);
            List<int> cats = model.SelectedCategories.ToList();
            foreach (var cat in cats)
            {
                await _catToProDb.AddAsync(new()
                {
                    CategoryId = cat,
                    ProductId = product.ProductId
                });
                await _catToProDb.SaveChangesAsync();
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

        }
    }
}
