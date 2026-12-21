using wirachain_backend.Clinics.Application.Resources.Basic;
using wirachain_backend.Doctors.Application.Resources.Basic;
using wirachain_backend.Patients.Application.Resources.Basic;
using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.MedicalConsultations.Application.Resources.Show;

public class MedicalConsultationResource
{
    public Guid Id { get; set; }
    public string Notes { get; set; }
    public string VisitReason { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public IList<PrescriptionItemResource> PrescriptionItems { get; set; } = new List<PrescriptionItemResource>();
    public PatientStatus PatientStatus { get; set; }
    public DateTime CheckInDateTime { get; set; }
    public DateTime CheckOutDateTime { get; set; }
    public TimeSpan DurationTimeSpan { get; set; }
    public BasicDoctorResource DoctorInCharge { get; set; } = null!;
    public BasicPatientResource Patient { get; set; } = null!;
    public BasicClinicResource Clinic { get; set; } = null!;
}
