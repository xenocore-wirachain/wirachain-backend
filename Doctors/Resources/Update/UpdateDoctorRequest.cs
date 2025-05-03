using wirachain_backend.Auth.Resources.Update;

namespace wirachain_backend.Doctors.Resources.Update;

public class UpdateDoctorRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public UpdateUserRequest User { get; set; }
}