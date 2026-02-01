using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IPaymentRepository : ICrudRepository<PaymentIdpay>
    {
        Task<PaymentIdpay> GetPaymentByOrderId(int orderId);
        Task<List<PaymentIdpay>> GetUserPayments(int userId);

        Task<bool> IsPayExsist(string id = "nullNull", long trackId = 88888888888888, string reportTrackId = "nullNull");
    }
}
