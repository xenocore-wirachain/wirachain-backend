namespace wirachain_backend.Auth.Resources.Create;

public class CreateUserRequest
{
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}