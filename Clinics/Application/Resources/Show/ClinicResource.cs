using wirachain_backend.Clinics.Domain.Models;

namespace wirachain_backend.Clinics.Resources.Show;

public class ClinicResource
{
    public long Id { get; set; }
    public string Ruc { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ClinicAdministratorResource Administrator { get; set; }
}