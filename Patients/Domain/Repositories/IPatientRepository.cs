using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.Patients.Domain.Repositories;

public interface IPatientRepository : IBaseRepository<Patient, Guid>
{
    
}