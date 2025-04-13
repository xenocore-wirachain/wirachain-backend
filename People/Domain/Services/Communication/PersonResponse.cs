using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.People.Domain.Services.Communication;

public class PersonResponse : BaseResponse<Person>
{
    public PersonResponse(Person? entity) : base(entity)
    {
    }

    public PersonResponse(string message) : base(message)
    {
    }
}