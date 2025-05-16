using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Clinics.Domain.Repositories;

public interface IPatientClinicPermissionRepository : IBaseRepository<PatientClinicPermission, Guid>
{
    Task<PageResult<Patient>> PageByClinicIdAsync(int pageIndex, int pageSize, long clinicId, string searchTerm);
    Task<PatientClinicPermission?> FindClinicPermissionByClinicIdAndPatientIdAsync(long clinicId, Guid patientId);
    Task<PatientClinicPermission?> FindClinicPermissionByClinicIdAsync(long clinicId);
}