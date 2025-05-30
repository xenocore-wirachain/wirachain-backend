namespace wirachain_backend.MedicalConsultations.Application.Commands.Create;

public class CreateMedicalConsultationCommand
{
    public string VisitReason { get; set; }
    public DateTime NextAppointmentDate { get; set; }
    public string Notes { get; set; }
    public DateTime ConsultationDate { get; set; }
    public TimeSpan CheckInTime { get; set; }
    public TimeSpan CheckOutTime { get; set; }
    public IList<long> MedicalTestIds { get; set; } = new List<long>();

}