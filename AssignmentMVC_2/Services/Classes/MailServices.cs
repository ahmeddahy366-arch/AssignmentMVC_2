using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.Settings;
using AssignmentMVC_2.Temblet;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AssignmentMVC_2.Services.Classes
{
    public class MailServices : IMailServices
    {
        private readonly MailSettings Setting;

        public MailServices(IOptions<MailSettings> options)
        {
            Setting = options.Value;
          
        }
        public async Task SendEmail(Email email)
        {
            if (string.IsNullOrWhiteSpace(Setting.Password))
            {
                throw new InvalidOperationException("SMTP password is not configured. Set MailSetting:Password using User Secrets.");
            }

            var mail = new MimeMessage();
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.From.Add(new MailboxAddress(Setting.Display,Setting.Email));
            mail.Body = new TextPart("HTML")
            {
               Text= email.Body
            };
            mail.Subject = email.Subject;

          
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(Setting.Host, Setting.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(Setting.Email, Setting.Password);
                await smtp.SendAsync(mail);
                await smtp.DisconnectAsync(true);
          
        }
    }
}
