using wirachain_backend.Patients.Domain.Models;

namespace wirachain_backend.Clinics.Domain.Models;

public class PatientClinic
{
    public Guid Id { get; set; }
    public bool IsRequired { get; set; }
    
    // Foreign Keys
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; }
    
    public Clinic Clinic { get; set; }
    public long ClinicId { get; set; }
}