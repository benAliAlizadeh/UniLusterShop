using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services.Admin
{
    public class AdminOrderService : IAdminOrderService
    {
        private readonly IOrderRepository _order;
        private readonly IUserRepository _user;
        private readonly IAddressRepository _add;
        public readonly IPaymentRepository _pay;
        public readonly ISellerRepository _seller;
        public readonly IDiscountCodeRepository _dis;
        public AdminOrderService(IOrderRepository order, IUserRepository user, IAddressRepository add, IPaymentRepository payment, ISellerRepository seller, IDiscountCodeRepository dis)
        {
            _order = order;
            _user = user;
            _add = add;
            _pay = payment;
            _seller = seller;
            _dis = dis;
        }

        public async Task<AdminOrderViewModel> GetDetail(int id)
        {
            var order = await _order.FindByIdAsync(id);
            var user = await _user.FindByIdAsync(order.UserId);
            var address = await _add.FindByIdAsync(order.AddressId);
            var pay = await _pay.GetPaymentByOrderId(id);
            var orderdetails = await _order.GetOrderDetail(id);
            var dis = await _dis.GetDiscountCodeById(order.DiscountCodeId);

            return new()
            {
                Address = address,
                Order = order,
                Payment = pay,
                User = user,
                OrderDetails = orderdetails,
                DiscountCode = dis
            };
        }

        public async Task<List<Order>> GetOrders()
        {
            return (List<Order>)await _order.GetAllAsync();
        }
    }
}
