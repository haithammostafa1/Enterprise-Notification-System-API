using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace BuisnessLayer
{
    public interface IEmailSender
    {
        Task<(bool IsSuccess, string ErrorMessage)> SendEmailAsync(string recipientEmail, string subject, string message);
    }

    public class MailKitEmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public MailKitEmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task<(bool IsSuccess, string ErrorMessage)> SendEmailAsync(string recipientEmail, string subject, string message)
        {
            try
            {
                var emailMessage = new MimeMessage();
                emailMessage.From.Add(new MailboxAddress(_config["EmailSettings:SenderName"], _config["EmailSettings:SenderEmail"]));
                emailMessage.To.Add(MailboxAddress.Parse(recipientEmail));
                emailMessage.Subject = subject;

                var builder = new BodyBuilder { HtmlBody = message };
                emailMessage.Body = builder.ToMessageBody();

                using var smtp = new MailKit.Net.Smtp.SmtpClient();
                await smtp.ConnectAsync(_config["EmailSettings:SmtpServer"], int.Parse(_config["EmailSettings:Port"]), SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config["EmailSettings:SenderEmail"], _config["EmailSettings:Password"]);
                await smtp.SendAsync(emailMessage);
                await smtp.DisconnectAsync(true);

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
