using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class OrderRepository : CrudRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<OrderDetail?> GetOrderDetail(int orderId, int productId, int productFeaturesId)
        {
            if (productFeaturesId == 0)
            {
                return await _context.OrderDetails.FirstOrDefaultAsync(d =>
                 d.OrderId == orderId && d.ProductId == productId);
            }
            return await _context.OrderDetails.FirstOrDefaultAsync(d =>
                 d.OrderId == orderId && d.ProductId == productId && d.ProductFeatureId == productFeaturesId);
        }

        public async Task<Order?> GetOrder(int userId)
        {
            return await _context.Orders.FirstOrDefaultAsync(o => o.UserId == userId && !o.IsFinaly);
        }

        public async Task AddOrderDetail(OrderDetail orderDetail)
        {
            await _context.OrderDetails.AddAsync(orderDetail);
        }

        public async Task RemoveOrderDetail(OrderDetail orderDetail)
        {
            _context.OrderDetails.Remove(orderDetail);
        }

        public async Task<List<CartOrderDetailsViewModel?>> GetOrderDetail(int orderId)
        {
            var model = await _context.OrderDetails.Where(d =>
                d.OrderId == orderId)
                .Include(c => c.Product).ThenInclude(c => c.Pictures)
                .Include(c => c.ProductFeature)
                .Select(c => new CartOrderDetailsViewModel()
                {
                    Count = c.Count,
                    OrderDetailId = orderId,
                    ProductId = c.ProductId,
                    ProductFeatureId = c.ProductFeatureId,
                    Price = c.Price,
                    ProductName = c.Product.ProductName,
                    ProductFeatureTitle = c.ProductFeature.Title,
                    QuantityInStock = c.Product.QuantityInStock,
                    PictureName = c.Product.Pictures.FirstOrDefault().Name,
                    ShippingCost = c.Product.ShippingCost,
                    SellerId = c.Product.SellerId
                })
                .ToListAsync();
            return model;
        }

        public async Task<List<OrderDetail?>> GetOrderDetails(int orderId) => await _context.OrderDetails
            .Where(d => d.OrderId == orderId)
            .Include(c => c.Product)
            .ToListAsync();

        public async Task<List<Order>> GetUserOrders(int userId) => await _context.Orders
            .Where(c => c.UserId == userId && c.IsFinaly)
            .OrderByDescending(c=> c.CreateDate)
            .ToListAsync();
    }
}
