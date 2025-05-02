using wirachain_backend.Auth.Domain.Services.Communication;
using wirachain_backend.Auth.Resources.Patch;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Doctors.Domain.Services.Communication;
using wirachain_backend.Doctors.Resources.Request;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Doctors.Domain.Services;

public interface IDoctorService
{
    Task<DoctorResponse> FindAsync(Guid id);
    Task<DoctorResponse> AddAsync(CreateDoctorRequest doctor);
    Task<DoctorResponse> UpdateAsync(Guid doctorId, Doctor doctor);
    Task<DoctorResponse> RemoveAsync(Guid doctorId);
    Task<PageResult<Doctor>> FindByPageAsync(int pageIndex, int pageSize, string searchTerm);
    Task<PageResult<Doctor>> PageByAdminIdAsync(int pageIndex, int pageSize, Guid adminId);
    Task<DoctorResponse> AssignDoctorToClinicAsync(Guid doctorId, long clinicId);
    Task ChangePasswordAsync(Guid doctorId, PatchPasswordResource patchPasswordResource);
}