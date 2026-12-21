using System.ComponentModel.DataAnnotations;

namespace wirachain_backend.MedicalConsultations.Application.Requests.Create;

public class PrescriptionItemRequest
{
    [Required, StringLength(200)]
    public string Medication { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Dose { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Route { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Frequency { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Duration { get; set; } = string.Empty;
    [StringLength(1000)]
    public string? Instructions { get; set; }
}
