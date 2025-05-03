using wirachain_backend.Clinics.Domain.Models;

namespace wirachain_backend.Clinics.Resources.Create;

public class CreateClinicRequest
{
    public string Ruc { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid AdministratorId { get; set; }
}