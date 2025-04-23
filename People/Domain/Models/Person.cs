using wirachain_backend.People.Domain.Models.Intermediate;
using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.Shared.Domain.Models;

namespace wirachain_backend.People.Domain.Models;

public class Person : AuditModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public IList<PersonIdentifier> Identifiers { get; set; } = new List<PersonIdentifier>(); 
}