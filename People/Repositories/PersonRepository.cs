using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.People.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.People.Repositories;

public class PersonRepository(AppDbContext context) : BaseRepository<Person, long>(context), IPersonRepository
{
    
}