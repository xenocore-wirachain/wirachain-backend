namespace wirachain_backend.MedicalConsultations.Application.Requests.Create;

public class CreateMedicalConsultationRequest
{
    public string VisitReason { get; set; } = string.Empty;
    public DateTime NextAppointmentDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime ConsultationDate { get; set; }
    public TimeSpan CheckInTime { get; set; }
    public TimeSpan CheckOutTime { get; set; }
    public IList<long> MedicalTestIds { get; set; } = new List<long>();
}