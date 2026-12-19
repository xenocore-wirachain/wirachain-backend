namespace wirachain_backend.Doctors.Application.Resources.Basic;

public class BasicDoctorResource
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime DateOfBirth { get; set; }
}