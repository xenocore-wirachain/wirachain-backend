using System.ComponentModel.DataAnnotations;

namespace wirachain_backend.Auth.Application.Requests.Create;

public class CreateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}