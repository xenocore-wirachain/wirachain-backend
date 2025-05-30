using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.MedicalTests.Domain.Models;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Models;

namespace wirachain_backend.MedicalConsultations.Domain.Models;

public class MedicalConsultation : AuditModel
{
    public Guid Id { get; set; }
    public string VisitReason { get; set; }
    public DateTime NextAppointmentDate { get; set; }
    public string Notes { get; set; }
    public DateTime ConsultationDate { get; set; }
    public TimeSpan CheckInTime { get; set; }
    public TimeSpan CheckOutTime { get; set; }
    // Foreign 
    public Doctor DoctorInCharge { get; set; }
    public Guid DoctorInChargeId { get; set; }
    
    public Patient Patient { get; set; }
    public Guid PatientId { get; set; }
    
    public Clinic Clinic { get; set; }
    public long ClinicId { get; set; }
    
    // Relations
    public IList<ConsultationMedicalTest> ConsultationMedicalTests { get; set; }
   
}