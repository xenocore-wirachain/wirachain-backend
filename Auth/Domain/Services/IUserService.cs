using wirachain_backend.Auth.Domain.Services.Communication;
using wirachain_backend.Auth.Resources.Requests;

namespace wirachain_backend.Auth.Domain.Services;

public interface IUserService
{
    Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest);
}