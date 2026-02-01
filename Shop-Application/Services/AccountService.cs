
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Shop_Application.Interfaces;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims; 
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Shop_Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly string _SessionKey = "CartSessein";
        private readonly string _CodeKey = "$iPLsWtX62";
        private readonly IUserRepository _userDb;
        private readonly IOrderRepository _orderDb;
        private readonly IProductRepository _productDb;
        private readonly ISmsService _sms;
        private readonly IEmailSender _mail;
        private readonly HttpContext _httpContext;

        public AccountService(IUserRepository userDb, ISmsService sms, IHttpContextAccessor httpContext, IProductRepository productDb, IOrderRepository orderDb, IEmailSender mail)
        {
            _userDb = userDb;
            _sms = sms;
            _httpContext = httpContext.HttpContext;
            _productDb = productDb;
            _orderDb = orderDb;
            _mail = mail;
        }

        public async Task<User> ActiveUser(RegisterPassAndName model)
        {
            var user = await _userDb.FindByIdAsync(model.UserId);

            user.FullName = model.FullName;
            user.Password = model.Password;
            user.IsActive = true;

            await _userDb.SaveChangesAsync();

            await _mail.SendEmailAsync("LusterShop2022@gmail.com", "ثیت نام", $"user : {user.UserId}");

            return user;
        }

        public async Task<RegisterPhoneConfirmationViewModel> GetPhoneConfirmationView(string phone)
        {
            Random random = new Random();
            int code = random.Next(10000, 99999);

            phone = await PhoneInDB(phone);
            var sendSms = await _sms.SendOtpMessage(code.ToString(), phone);

            _httpContext.Session.SetString(_CodeKey, code.ToString());

            return new()
            {
                PhoneNumber = phone
            };

        }

        public async Task<bool> IsNumberExist(string number)
        {
            try
            {
                number = await PhoneInDB(number);
                return await _userDb.IsNumberExsist(number);

            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsValidNumber(string number)
        {
            try
            {
                var r = new Regex(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$");
                return r.IsMatch(number);
            }
            catch
            {
                return false;
            }
        }

        public string PersianToEnglish(string persianStr)
        {
            Dictionary<string, string> LettersDictionary = new Dictionary<string, string>
            {
                ["۰"] = "0",
                ["۱"] = "1",
                ["۲"] = "2",
                ["۳"] = "3",
                ["۴"] = "4",
                ["۵"] = "5",
                ["۶"] = "6",
                ["۷"] = "7",
                ["۸"] = "8",
                ["۹"] = "9"
            };
            return LettersDictionary.Aggregate(persianStr, (current, item) =>
                         current.Replace(item.Key, item.Value));
        }

        public async Task<bool> UserLogin(LoginViewModel model)
        {
            model.PhoneNumber = await PhoneInDB(model.PhoneNumber);
            User user = await _userDb.FindByLoginInformation(model.PhoneNumber, model.Password);
            if (user == null)
            {
                return false;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.PhoneNumber),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim("PhoneNumber", user.PhoneNumber),
                new Claim(ClaimTypes.Role, user.Role.Name.ToString()),
                new Claim("UserId",user.UserId.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);


            var principal = new ClaimsPrincipal(claimsIdentity);
            var properties = new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            };
            await _httpContext.SignInAsync(principal, properties);

            await AddOrderDetails(user.UserId);

            await _mail.SendEmailAsync("LusterShop2022@gmail.com", "ورود", $"user : {user.UserId}");

            return true;
        }

        public async Task AddOrderDetails(int userId)
        {
            List<CartOrderDetailsViewModel> orderDetails = new();
            var value = _httpContext.Session.GetString(_SessionKey);
            if (value != null)
            {
                orderDetails = JsonConvert.DeserializeObject<List<CartOrderDetailsViewModel>>(value);
                if (orderDetails.Count > 0)
                {
                    var order = await _orderDb.GetOrder(userId);
                    if (order != null)
                    {
                        foreach (var item in orderDetails)
                        {
                            var product = await _productDb.GetProductById(item.ProductId);
                            if (product != null)
                            {
                                OrderDetail orderDetail;
                                if (product.HasVariety == "color" || product.HasVariety == "size")
                                {
                                    orderDetail = await _orderDb.GetOrderDetail(order.OrderId, item.ProductId, (int)item.ProductFeatureId);
                                    if (orderDetail != null)
                                    {
                                        orderDetail.Count = item.Count;

                                        await _orderDb.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        orderDetail = new OrderDetail()
                                        {
                                            OrderId = order.OrderId,
                                            ProductId = item.ProductId,
                                            Price = item.Price,
                                            ProductFeatureId = item.ProductFeatureId,
                                            Count = item.Count
                                        };
                                        await _orderDb.AddOrderDetail(orderDetail);
                                        await _orderDb.SaveChangesAsync();
                                    }
                                }
                                else
                                {
                                    orderDetail = await _orderDb.GetOrderDetail(order.OrderId, item.ProductId, 0);
                                    if (orderDetail != null)
                                    {
                                        orderDetail.Count = item.Count;

                                        await _orderDb.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        orderDetail = new OrderDetail()
                                        {
                                            OrderId = order.OrderId,
                                            ProductId = item.ProductId,
                                            Price = item.Price,
                                            Count = item.Count
                                        };
                                        await _orderDb.AddOrderDetail(orderDetail);
                                        await _orderDb.SaveChangesAsync();
                                    }
                                }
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
                        await _orderDb.AddAsync(order);
                        await _orderDb.SaveChangesAsync();

                        foreach (var item in orderDetails)
                        {
                            var product = await _productDb.GetProductById(item.ProductId);
                            if (product != null)
                            {
                                OrderDetail orderDetail;
                                if (product.HasVariety == "color" || product.HasVariety == "size")
                                {
                                    orderDetail = new OrderDetail()
                                    {
                                        OrderId = order.OrderId,
                                        ProductId = item.ProductId,
                                        Price = item.Price,
                                        ProductFeatureId = item.ProductFeatureId,
                                        Count = item.Count
                                    };
                                }
                                else
                                {
                                    orderDetail = new OrderDetail()
                                    {
                                        OrderId = order.OrderId,
                                        ProductId = item.ProductId,
                                        Price = item.Price,
                                        Count = item.Count

                                    };
                                }
                                await _orderDb.AddOrderDetail(orderDetail);
                                await _orderDb.SaveChangesAsync();
                            }
                        }
                    }
                }
            }
        }

        public async Task<bool> UserLogout()
        {
            if (_httpContext.User.Identity is { IsAuthenticated: true })
            {
                await _httpContext.SignOutAsync();
                return true;
            }
            return false;
        }

        public async Task<User> UserRegisterByPhone(string phone)
        {
            int amLength = phone.Length;
            phone = phone.Substring(amLength - 10, 10);
            User user = new()
            {
                PhoneNumber = phone,
                FullName = phone,
                Amount = 0,
                RegisterDateTime = DateTime.Now,
                IsActive = false,
                RoleId = (int)RoleEnum.User,
                ImageName = "defult.png"
            };

            await _userDb.AddAsync(user);
            await _userDb.SaveChangesAsync();
            return user;
        }

        public async Task<User> ChangePassword(ChangePassViewModel model)
        {
            model.PhoneNumber = await PhoneInDB(model.PhoneNumber);
            User user = await _userDb.GetUserByPhone(model.PhoneNumber);
            user.Password = model.Password;
            await _userDb.UpdateAsync(user);
            await _userDb.SaveChangesAsync();

            return user;
        }

        public async Task<string> PhoneInDB(string phone)
        {
            int amLength = phone.Length;
            return phone.Substring(amLength - 10, 10);
        }
    }
}
