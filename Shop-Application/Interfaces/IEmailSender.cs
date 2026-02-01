using System.Threading.Tasks;

namespace Shop_Application.Interfaces
{
    public interface IEmailSender
    {
        public Task SendEmailAsync(string toEmail, string subject, string message, bool isMessageHtml = true);
    }
}
