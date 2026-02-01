using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResViewModel> Create(PaymentViewModel model);
        Task<ConfirmTheTransactionResVm> Verify(SendVerifyRequest model);
    }
}
