namespace wirachain_backend.Auth.Application.Commands;

public class CreateUserCommand
{
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}