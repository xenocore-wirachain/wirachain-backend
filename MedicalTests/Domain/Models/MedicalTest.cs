using wirachain_backend.Clinics.Domain.Models;

namespace wirachain_backend.MedicalTests.Domain.Models;

public class MedicalTest
{
    public long Id { get; set; }
    public string Name = string.Empty;
    
    // Relations (Multiple)
    public IList<MedicalTestClinic> MedicalTestClinics { get; set; } = new List<MedicalTestClinic>();
}