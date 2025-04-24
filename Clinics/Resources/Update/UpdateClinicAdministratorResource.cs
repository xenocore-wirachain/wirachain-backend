using wirachain_backend.Auth.Resources.Update;

namespace wirachain_backend.Clinics.Resources.Update;

public class UpdateClinicAdministratorResource
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public UpdateUserResource User { get; set; }
}