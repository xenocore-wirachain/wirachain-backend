using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.MedicalConsultations.Application.Requests.Create;

namespace wirachain_backend.MedicalConsultations.Application.Commands.Create;

public class CreateMedicalConsultationCommand
{
    public string VisitReason { get; set; } = String.Empty;
    public DateTime NextAppointmentDate { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public PatientStatus PatientStatus { get; set; } = PatientStatus.Stable;
    public string Notes { get; set; } = string.Empty;
    public DateTime CheckInDateTime { get; set; }
    public DateTime CheckOutDateTime { get; set; }
    public IList<long> MedicalTestIds { get; set; } = new List<long>();
    public IList<PrescriptionItemRequest> PrescriptionItems { get; set; } = new List<PrescriptionItemRequest>();

}
