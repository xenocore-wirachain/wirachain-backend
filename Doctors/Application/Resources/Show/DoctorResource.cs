using wirachain_backend.Auth.Resources.Show;
using wirachain_backend.Clinics.Application.Resources.Basic;
using wirachain_backend.Clinics.Application.Resources.Show;
using wirachain_backend.MedicalSpecialties.Application.Resources.Show;
namespace wirachain_backend.Doctors.Application.Resources.Show;

public class DoctorResource
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public UserResource User { get; set; } = null!;
    public IList<MedicalSpecialtyResource> MedicalSpecialties { get; set; } = [];
    public IList<BasicClinicResource> Clinics { get; set; } = [];
}
