using wirachain_backend.Auth.Resources.Show;

namespace wirachain_backend.Patients.Application.Resources.Show;

public class PatientResource
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; }
    public UserResource User { get; set; }
    public DateTime DateOfBirth { get; set; }
}