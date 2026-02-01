using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shop_Domain.ViewModels;


namespace Shop_Domain.Interfaces
{
    public interface IOrderRepository : ICrudRepository<Order>
    {
        Task<OrderDetail> GetOrderDetail(int orderId, int productId, int productFeaturesId);
        Task<List<CartOrderDetailsViewModel?>> GetOrderDetail(int orderId);

        Task<Order> GetOrder(int userId);
        Task<List<Order>> GetUserOrders(int userId);

        Task AddOrderDetail(OrderDetail orderDetail);

        Task RemoveOrderDetail(OrderDetail orderDetail);
        Task<List<OrderDetail?>> GetOrderDetails(int orderId);
    }
}
