using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Permissions.Domain.Models;

namespace wirachain_backend.Patients.Domain.Models;

public class Patient : Person
{
    // Foreign Key
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public IList<PatientClinicPermission> PatientClinicPermissions { get; set; } = new List<PatientClinicPermission>();
}