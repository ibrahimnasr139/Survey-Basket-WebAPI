using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using SurveyBasketApi.Settings;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class EmailService : IEmailSender
    {
        private readonly MailSettings _emailSettings;
        public EmailService(IOptions<MailSettings> emailSettings)
        {
            this._emailSettings = emailSettings.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // 1] Email [From]
            var message = new MimeMessage
            {
                Sender = MailboxAddress.Parse(_emailSettings.Mail),
                Subject = subject
            };

            // 2] Email [To]
            message.To.Add(MailboxAddress.Parse(email));

            // 3] Email [Body]
            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            message.Body = builder.ToMessageBody();

            // 4] Send Email
            using (var smtp = new SmtpClient())
            {
                smtp.Connect(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.StartTls);
                smtp.Authenticate(_emailSettings.Mail, _emailSettings.Password);

                await smtp.SendAsync(message);
                smtp.Disconnect(true);
            }

        }
    }
}
