using Microsoft.AspNetCore.Http;
using Shop_Application.Interfaces;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System.Text.RegularExpressions;

namespace Shop_Application.Services
{
    public class ManageService : IManageService
    {
        private readonly HttpContext _httpContext;
        private readonly IUserRepository _userDb;
        private readonly IAddressRepository _addDb;
        private readonly IOrderRepository _orderDb;
        private readonly IPaymentRepository _payDb;
        private readonly IProductService _proDb;
        public ManageService(IHttpContextAccessor httpContext, IUserRepository userDb, IAddressRepository addDb, IOrderRepository orderDb, IPaymentRepository payDb, IProductService proDb)
        {
            _httpContext = httpContext.HttpContext;
            _userDb = userDb;
            _addDb = addDb;
            _orderDb = orderDb;
            _payDb = payDb;
            _proDb = proDb;
        }


        public async Task<ManageViewModel> Manage()
        {
            int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);

            List<OrderViewModel> order = new();

            var o = await _orderDb.GetUserOrders(userId);
            foreach (var orderItem in o)
            {
                string status = "";
                switch (orderItem.Status)
                {
                    case OrderStatus.Unknown:
                        status = "معلق";
                        break;
                    case OrderStatus.Sending:
                        status = "در حال ارسال";
                        break;
                    case OrderStatus.Sent:
                        status = "ارسال شد";
                        break;
                    case OrderStatus.Canceled:
                        status = "لغو شده";
                        break;
                }

                decimal price = 0;
                var detail = await _orderDb.GetOrderDetails(orderItem.OrderId);
                foreach (var detailItem in detail)
                {
                    price += (detailItem.Price * detailItem.Count);
                }

                order.Add(new()
                {
                    OrderDate = orderItem.CreateDate,
                    OrderId = orderItem.OrderId,
                    Status = status,
                    Price = price
                });
            }

            var u = await _userDb.FindByIdAsync(userId);

            string role = "";
            if (_httpContext.User.IsInRole("User"))
            {
                role = "مشتری";
            }
            else if (_httpContext.User.IsInRole("Seller"))
            {
                role = "فروشنده";
            }
            else if (_httpContext.User.IsInRole("Admin"))
            {
                role = "ادمین";
            }
            else if (_httpContext.User.IsInRole("Owner"))
            {
                role = "مدیر";
            }

            UserViewModel user = new()
            {
                Bio = u.Bio,
                BirthDay = u.BirthDay,
                Email = u.Email,
                FullName = u.FullName,
                ImageName = u.ImageName,
                NationalCode = u.NationalCode,
                PhoneNumber = u.PhoneNumber,
                RegisterDateTime = u.RegisterDateTime,
                ShabaNumber = u.ShabaNumber,
                Telephone = u.Telephone,
                Work = u.Work,
                UserId = u.UserId,
                Role = role
            };

            ManageViewModel model = new()
            {
                Addresses = await _addDb.GetUserAddresses(userId),
                Orders = order,
                Payments = await _payDb.GetUserPayments(userId),
                User = user
            };

            return model;
        }

        public async Task<bool> IsValidDate(string date)
        {
            try
            {
                var r = new Regex(@"/^[1-4]\d{3}\/((0[1-6]\/((3[0-1])|([1-2][0-9])|(0[1-9])))|((1[0-2]|(0[7-9]))\/(30|([1-2][0-9])|(0[1-9]))))$/");
                return r.IsMatch(date);
            }
            catch
            {
                return false;
            }
        }

        public async Task UpdateUser(UserViewModel model)
        {
            var user = await _userDb.FindByIdAsync(model.UserId);

            user.Bio = model.Bio;
            user.BirthDay = model.BirthDay;
            user.Email = model.Email;
            user.NationalCode = model.NationalCode;
            user.FullName = model.FullName;
            user.ShabaNumber = model.ShabaNumber;
            user.Telephone = model.Telephone;
            user.Work = model.Work;

            if (model.Image?.Length > 0)
            {
                string imageName = $"{model.FullName}" + Guid.NewGuid() + Path.GetExtension(model.Image.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "UserProfile",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.Image.CopyTo(stream);
                }
                user.ImageName = imageName;
            }

            await _userDb.UpdateAsync(user);
            await _userDb.SaveChangesAsync();
        }

        public async Task AddAddress(CheckoutPostWithoutAddress model)
        {
            int userId = int.Parse(_httpContext.User.FindFirst("UserId").Value);
            Address address = new()
            {
                City = model.City,
                NationalCode = model.NationalCode,
                No = model.No,
                Ostan = model.Ostan,
                PhoneNumber = model.PhoneNumber,
                Postal = model.Postal,
                PostCode = model.PostCode,
                ReceiverFullName = model.ReceiverFullName,
                Unit = model.Unit,
                UserId = userId,
                CreateDate = DateTime.Now
            };

            var addressadd = await _proDb.AddAddress(address);
        }
    }
}
