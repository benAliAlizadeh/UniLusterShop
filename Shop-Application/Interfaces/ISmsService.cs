using Shop_Domain.ViewModels.SmsModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface ISmsService
    {
        Task<SmsSendResponse> SendMessage(string text, List<string> numbers);
        Task<SmsSendResponse> SendMessage(string text, string number);
        Task<VerifySmsSendResponse> SendOtpMessage(string otpCode, string number);
    }
}
