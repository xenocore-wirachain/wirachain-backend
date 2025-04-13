using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Clinics.Domain.Services;
using wirachain_backend.People.Domain.Repositories;
using wirachain_backend.People.Domain.Services;
using wirachain_backend.People.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.People.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _personRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public PersonService(IPersonRepository personRepository, IUnitOfWork unitOfWork)
    {
        _personRepository = personRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PersonResponse> FindAsync(long id)
    {
        var existingPerson = await _personRepository.FindAsync(id);
        if(existingPerson is null)
            return new PersonResponse("Person not found");
        return new PersonResponse(existingPerson);
    }

    public Task<PersonResponse> RemoveAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<PersonResponse> AddAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<PersonResponse> UpdateAsync(long id)
    {
        throw new NotImplementedException();
    }
}