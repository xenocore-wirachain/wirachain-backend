using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.Doctors.Resources.Request;

public class CreateDoctorRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public long ClinicId { get; set; } // First Clinic
    public UserType Type { get; set; }
}