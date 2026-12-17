using DemoAssign2.MailHelpers;
using DemoAssign2.Services.interfaces;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;
using System.Net.Mail;
using MailKit;


namespace DemoAssign2.Services.Classes
{
    public class MailService:interfaces.IMailService
    {
        private readonly MailSettings _settings;
        public MailService(IOptions<MailSettings> options)
        {
            _settings = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            // build message
            var mail = new MimeMessage { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_settings.DisplayName,_settings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            //connection step ser
            using var smtp = new MailKit.Net.Smtp.SmtpClient();
            await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
