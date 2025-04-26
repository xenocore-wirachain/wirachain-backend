using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Clinics.Domain.Repositories;

public interface IClinicRepository : IBaseRepository<Clinic, long>
{
    Task<PageResult<Clinic>> ListByPageAsync(int page = 1, int pageSize = 10, string? search = "");
}