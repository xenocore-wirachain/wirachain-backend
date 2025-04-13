using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.People.Domain.Models.Intermediate;

public class PersonIdentifier
{
    public Guid Id { get; set; }
    public IdentificationType IdentificationType { get; set; }
    
    public long PersonId { get; set; }
    public Person Person { get; set; }
}