namespace wirachain_backend.MedicalSpecialties.Application.Resources.Show;

public class MedicalSpecialtyResource
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}