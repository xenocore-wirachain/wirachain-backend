using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Clinics.Domain.Repositories;

public interface IClinicAdministratorRepository : IBaseRepository<AdministratorClinic, Guid>
{
    Task<AdministratorClinic?> FindByEmailAsync(string email);
    Task<PageResult<AdministratorClinic>> ListByPageAsync(int pageIndex, int pageSize, string searchTerm = "");
}