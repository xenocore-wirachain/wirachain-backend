using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.Auth.Resources.Requests;

public class RegisterRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string Phone { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
}