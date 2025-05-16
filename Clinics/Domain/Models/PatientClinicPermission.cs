using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Patients.Domain.Models;

namespace wirachain_backend.Clinics.Domain.Models;

public class PatientClinicPermission
{
    public Guid Id { get; set; }
    public bool IsRequired { get; set; }
    public bool IsActive { get; set; }
    // Foreign Keys
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; }
    
    public Clinic Clinic { get; set; }
    public long ClinicId { get; set; }
    public Guid? RequiredByDoctorId { get; set; }
    public Doctor? RequiredByDoctor { get; set; }
}