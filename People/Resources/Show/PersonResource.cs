using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.People.Resources.Show;

public class PersonResource
{
    public long Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = String.Empty;
    public DateTime Birthday { get; set; } = DateTime.MinValue;
}