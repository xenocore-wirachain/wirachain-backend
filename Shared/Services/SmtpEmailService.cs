using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using wirachain_backend.Shared.Domain.Services;
using wirachain_backend.Shared.Settings;

namespace wirachain_backend.Shared.Services;

public class SmtpEmailService(IOptions<EmailSettings> options) : IEmailService
{
    private readonly EmailSettings _settings = options.Value;

    public async Task SendAsync(string to, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host))
            throw new InvalidOperationException("SMTP server is not configured (EmailSettings:Host).");

        using var message = new MailMessage(_settings.From, to, subject, body)
        {
            IsBodyHtml = false
        };
        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            EnableSsl = _settings.EnableSsl,
            Credentials = new NetworkCredential(_settings.User, _settings.Password)
        };
        await client.SendMailAsync(message);
    }
}
