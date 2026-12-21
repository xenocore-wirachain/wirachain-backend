namespace wirachain_backend.MedicalConsultations.Domain.Models;

// Prototype data only; this is not a signed or legally valid prescription.
public class Prescription
{
    public Guid Id { get; set; }
    public Guid MedicalConsultationId { get; set; }
    public MedicalConsultation MedicalConsultation { get; set; } = null!;
    public IList<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
}
