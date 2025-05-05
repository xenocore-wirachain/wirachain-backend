using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.Shared.Domain.Models;

namespace wirachain_backend.Auth.Domain.Models;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string HashedPassword { get; set; }
    public UserType Type { get; set; }
    
    public Doctor? Doctor { get; set; } = null;
    public Patient? Patient { get; set; } = null;
    public AdministratorClinic? ClinicAdministrator { get; set; } = null;
}