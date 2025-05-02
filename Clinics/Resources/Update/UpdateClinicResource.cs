namespace wirachain_backend.Clinics.Resources.Update;

public class UpdateClinicResource
{
    public string Ruc { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid AdministratorId { get; set; }
}