
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using System.Net.Mail;
using System.Net;
using Shop_Application.Interfaces;
//using MimeKit;
//using MailKit.Net.Smtp;
//using MailKit.Security;

namespace Shop_Application.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public Task SendEmailAsync(string toEmail, string subject, string message,
            bool isMessageHtml = true)
        {
            try
            {

                string host = _configuration.GetSection("EmailSettings:Host").Value;//smtp.gmail.com
                int port = int.Parse(_configuration.GetSection("EmailSettings:Port").Value);//587
                string username = _configuration.GetSection("EmailSettings:Mail").Value;
                string password = _configuration.GetSection("EmailSettings:Password").Value;
                string diplayName = _configuration.GetSection("EmailSettings:DisplayName").Value;

                //var email = new MimeMessage();
                //email.Sender = MailboxAddress.Parse(username);
                //email.To.Add(MailboxAddress.Parse(toEmail));
                //email.Subject = subject;
                //var builder = new BodyBuilder();
                //builder.HtmlBody = message;
                //email.Body = builder.ToMessageBody();
                //using var smtp = new SmtpClient();
                //smtp.Connect(host, port, SecureSocketOptions.StartTls);
                //smtp.Authenticate(username, password);
                //await smtp.SendAsync(email);
                //smtp.Disconnect(true);





                MailMessage mail = new MailMessage();
                SmtpClient smtpServer = new SmtpClient(host);
                mail.From = new MailAddress(username, diplayName);
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = message;
                mail.IsBodyHtml = isMessageHtml;

                smtpServer.Port = port;
                smtpServer.UseDefaultCredentials = false;
                smtpServer.Credentials = new System.Net.NetworkCredential(username, password);
                smtpServer.EnableSsl = true;

                smtpServer.Send(mail);

                //using (var client = new SmtpClient())
                //{

                //    var credentials = new NetworkCredential()
                //    {
                //        UserName = username, // without @gmail.com
                //        Password = password
                //    };

                //    client.Credentials = credentials;
                //    client.Host = host;//smtp.gmail.com
                //    client.Port = port;//587
                //    client.EnableSsl = true;

                //    using var emailMessage = new MailMessage()
                //    {
                //        To = { new MailAddress(toEmail) },
                //        From = new MailAddress(username, "NoReplay"), // with @gmail.com
                //        Subject = subject,
                //        Body = message,
                //        IsBodyHtml = isMessageHtml
                //    };

                //    client.Send(emailMessage);
                //}

                return Task.CompletedTask;
            }
            catch
            {
                throw;
            }
        }
    }
}
