using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.MedicalTests.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.MedicalTests.Domain.Repositories;

public interface IMedicalTestClinicRepository : IBaseRepository<MedicalTestClinic, Guid>
{
    Task<IEnumerable<MedicalTest>> ListAllByClinicAdministratorIdAsync(Guid clinicAdministratorId);    
}