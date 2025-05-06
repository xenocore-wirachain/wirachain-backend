using wirachain_backend.Doctors.Domain.Models;

namespace wirachain_backend.Clinics.Domain.Models;

public class Clinic
{
    public long Id { get; set; }
    public string Ruc { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    
    // Relations (Multiple)
    public IList<DoctorClinic> DoctorClinics { get; set; } = new List<DoctorClinic>();
    public IList<PatientClinic> PatientClinics { get; set; } = new List<PatientClinic>();
    public IList<MedicalTestClinic> MedicalTestClinics { get; set; } = new List<MedicalTestClinic>();
    
    // Foreign
    public ClinicAdministrator ClinicAdministrator { get; set; }
    public Guid AdministratorId { get; set; }
}