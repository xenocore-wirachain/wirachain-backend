using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Services.Communication;
using wirachain_backend.People.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.Clinics.Domain.Services;

public interface IClinicService
{
    Task<ClinicResponse> FindAsync(long id);
    Task<ClinicResponse> RemoveAsync(long id);
    Task<ClinicResponse> AddAsync(long id);
    Task<ClinicResponse> UpdateAsync(long id);
}