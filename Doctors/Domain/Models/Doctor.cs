using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Permissions.Domain.Models;

namespace wirachain_backend.Doctors.Domain.Models;

public class Doctor : Person
{
    
    // Foreign Key
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public IList<DoctorClinic> DoctorClinics { get; set; } = new List<DoctorClinic>();
    public IList<DoctorMedicalSpecialty> DoctorMedicalSpecialties { get; set; } = new List<DoctorMedicalSpecialty>();
    public IList<PatientClinicPermission> PatientClinicsPermissions { get; set; } = new List<PatientClinicPermission>();
}