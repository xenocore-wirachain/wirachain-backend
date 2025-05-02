using wirachain_backend.Auth.Domain.Services.Communication;
using wirachain_backend.Auth.Resources.Patch;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Services.Communication;
using wirachain_backend.Clinics.Resources.Request;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Clinics.Domain.Services;

public interface IClinicAdministratorService
{
    Task<PageResult<ClinicAdministrator>> ListByPageAsync(int pageIndex, int pageSize, string searchTerm);
    Task<ClinicAdministratorResponse> FindAsync(Guid id);
    Task<ClinicAdministratorResponse> RemoveAsync(Guid id);
    Task<ClinicAdministratorResponse> AddAsync(CreateClinicAdministratorRequest admin);
    Task<ClinicAdministratorResponse> UpdateAsync(Guid id, ClinicAdministrator admin);
    Task ChangePasswordAsync(Guid id, PatchPasswordResource patchPasswordResource);
}