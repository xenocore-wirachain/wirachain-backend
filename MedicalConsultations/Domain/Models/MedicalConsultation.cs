using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Models;

namespace wirachain_backend.MedicalConsultations.Domain.Models;

public class MedicalConsultation : AuditModel
{
    public Guid Id { get; set; }
    public string Description { get; set; }
    public DateTime ConsultationDate { get; set; }
    
    // Foreign 
    public Doctor DoctorInCharge { get; set; }
    public Guid DoctorInChargeId { get; set; }
    
    public Patient Patient { get; set; }
    public Guid PatientId { get; set; }
    
    public Clinic Clinic { get; set; }
    public long ClinicId { get; set; }
}