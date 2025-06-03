using wirachain_backend.Auth.Domain.Models;

namespace wirachain_backend.Security.Application.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}