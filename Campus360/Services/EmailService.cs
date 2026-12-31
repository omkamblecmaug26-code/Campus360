using Campus360.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Campus360.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string htmlMessage)
        {
            var email = new MimeMessage();

            string senderName =
                _configuration["EmailSettings:SenderName"]!;

            string senderEmail =
                _configuration["EmailSettings:SenderEmail"]!;

            email.From.Add(
                new MailboxAddress(senderName, senderEmail));

            email.To.Add(MailboxAddress.Parse(toEmail));

            email.Subject = subject;

            email.Body = new BodyBuilder
            {
                HtmlBody = htmlMessage
            }.ToMessageBody();

            using var smtp = new SmtpClient();

            string host =
                _configuration["EmailSettings:SmtpServer"]!;

            int port =
                int.Parse(_configuration["EmailSettings:Port"]!);

            string username =
                _configuration["EmailSettings:Username"]!;

            string password =
                _configuration["EmailSettings:Password"]!;

            await smtp.ConnectAsync(
                host,
                port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(username, password);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }
    }
}