using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.People.Domain.Repositories;

public interface IPersonRepository : IBaseRepository<Person, long>
{
}