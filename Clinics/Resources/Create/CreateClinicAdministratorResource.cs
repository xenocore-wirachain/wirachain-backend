using wirachain_backend.Auth.Resources.Create;

namespace wirachain_backend.Clinics.Resources.Create;

public class CreateClinicAdministratorResource
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public CreateUserResource User { get; set; }
}