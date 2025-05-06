using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.People.Domain.Models;

namespace wirachain_backend.Clinics.Domain.Models;

public class ClinicAdministrator : Person
{
    public IList<Clinic> Clinics { get; set; } = new List<Clinic>();
    
    // Foreign
    public User User { get; set; } = null!;
    public Guid UserId { get; set; }
    
}