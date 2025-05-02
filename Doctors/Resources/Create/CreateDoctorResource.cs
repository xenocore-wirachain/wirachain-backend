using wirachain_backend.Auth.Resources.Create;

namespace wirachain_backend.Doctors.Resources.Create;

public class CreateDoctorResource
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public long ClinicId { get; set; }
    public DateTime DateOfBirth { get; set; }
    public CreateUserResource User { get; set; }
}