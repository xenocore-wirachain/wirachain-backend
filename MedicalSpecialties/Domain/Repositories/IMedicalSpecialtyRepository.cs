using wirachain_backend.MedicalSpecialties.Domain.Model;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.MedicalSpecialties.Domain.Repositories;

public interface IMedicalSpecialtyRepository : IBaseRepository<MedicalSpecialty, long>
{
    Task<IEnumerable<MedicalSpecialty>> ListMedicalSpecialtiesByIdListAsync(IList<long> ids);
}