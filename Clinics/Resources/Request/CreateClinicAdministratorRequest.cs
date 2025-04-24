using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.Clinics.Resources.Request;

public class CreateClinicAdministratorRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public UserType Type { get; set; }
}