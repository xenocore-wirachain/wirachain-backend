namespace wirachain_backend.Shared.Domain.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
}
