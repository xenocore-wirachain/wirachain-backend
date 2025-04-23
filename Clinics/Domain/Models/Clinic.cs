namespace wirachain_backend.Clinics.Domain.Models;

public class Clinic
{
    public long Id { get; set; }
    public string Ruc { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    
    // Foreign
    public ClinicAdministrator Administrator { get; set; }
    public Guid AdministratorId { get; set; }
}