using Shop_Domain.Entities.Users;
using Shop_Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces.Admin
{
    public interface IAdminOrderService
    {
        Task<List<Order>> GetOrders();
        Task<AdminOrderViewModel> GetDetail(int id);
    }
}
