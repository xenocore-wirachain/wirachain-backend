namespace wirachain_backend.MedicalConsultations.Application.Resources.Show;

public class PrescriptionItemResource
{
    public string Medication { get; set; } = string.Empty;
    public string Dose { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string? Instructions { get; set; }
}
