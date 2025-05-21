namespace wirachain_backend.MedicalConsultations.Application.Commands;

public class CreateMedicalConsultationCommand
{
    public string Description { get; set; } = string.Empty;
    public DateTime ConsultationDate { get; set; }
}