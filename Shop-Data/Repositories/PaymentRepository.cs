using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Users;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class PaymentRepository : CrudRepository<PaymentIdpay>, IPaymentRepository
    {
        public PaymentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<PaymentIdpay> GetPaymentByOrderId(int orderId) => await _context.PaymentIdpays
            .FirstOrDefaultAsync(c => c.OrderId == orderId);

        public async Task<List<PaymentIdpay>> GetUserPayments(int userId) => await _context.PaymentIdpays
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreationDate)
            .ToListAsync();

        public async Task<bool> IsPayExsist(string id = "nullNull", long trackId = 88888888888888, string reportTrackId = "nullNull") => await _context.PaymentIdpays.AnyAsync(c => c.ResId == id || c.ReportTrackId == reportTrackId || c.TrackId == trackId);

    }
}
