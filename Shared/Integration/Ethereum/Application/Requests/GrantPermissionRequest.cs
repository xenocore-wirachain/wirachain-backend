namespace wirachain_backend.Shared.Application.Requests.Blockchain;

public class GrantPermissionRequest
{
    public long ClinicId { get; set; }
    public Guid PatientId { get; set; }
}