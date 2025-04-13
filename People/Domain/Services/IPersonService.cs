using wirachain_backend.People.Domain.Services.Communication;

namespace wirachain_backend.People.Domain.Services;

public interface IPersonService
{
    Task<PersonResponse> FindAsync(long id);
    Task<PersonResponse> RemoveAsync(long id);
    Task<PersonResponse> AddAsync(long id);
    Task<PersonResponse> UpdateAsync(long id);
}