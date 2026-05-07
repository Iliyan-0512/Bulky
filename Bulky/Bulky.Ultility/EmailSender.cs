using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System.Threading.Tasks;

namespace BulkyBook.Utility
{
    public class EmailSender : IEmailSender
    {
        private readonly string _smtpPassword;
        private readonly string _smtpUsername;

        public EmailSender(IConfiguration _config)
        {
            // Тук взимаме данните, които ти вече написа в appsettings.json
            _smtpUsername = _config.GetValue<string>("EmailSettings:SmtpUsername");
            _smtpPassword = _config.GetValue<string>("EmailSettings:SmtpPassword");
        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var emailToSend = new MimeMessage();
            emailToSend.From.Add(MailboxAddress.Parse(_smtpUsername));
            emailToSend.To.Add(MailboxAddress.Parse(email));
            emailToSend.Subject = subject;
            emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlMessage };

            using (var emailClient = new SmtpClient())
            {
                // Свързване с Gmail сървъра
                emailClient.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                // Аутентикация с твоя имейл и 16-символната парола
                emailClient.Authenticate(_smtpUsername, _smtpPassword);
                emailClient.Send(emailToSend);
                emailClient.Disconnect(true);
            }

            return Task.CompletedTask;
        }
    }
}