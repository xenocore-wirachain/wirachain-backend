using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Services.Communication;

namespace wirachain_backend.Clinics.Domain.Services;

public interface IClinicService
{
    Task<ClinicResponse> FindAsync(long id);
    Task<ClinicResponse> RemoveAsync(long id);
    Task<ClinicResponse> AddAsync(Clinic clinic);
    Task<ClinicResponse> UpdateAsync(long id, Clinic clinic);
}