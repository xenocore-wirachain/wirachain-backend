namespace wirachain_backend.MedicalConsultations.Application.Requests.Create;

public class CreateMedicalConsultationRequest
{
    public string Description { get; set; } = string.Empty;
    public DateTime ConsultationDate { get; set; }
}