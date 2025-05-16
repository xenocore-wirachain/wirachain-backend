using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Services.Communication;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.Clinics.Repositories;

public class PatientClinicPermissionRepository(AppDbContext context)
    : BaseRepository<PatientClinicPermission, Guid>(context), IPatientClinicPermissionRepository
{
    public async Task<PageResult<Patient>> PageByClinicIdAsync(int pageIndex, int pageSize, long clinicId,
        string searchTerm)
    {
        var query = DbSet.Where(patientClinic => patientClinic.ClinicId == clinicId)
            .Include(patientClinic => patientClinic.Patient).AsQueryable();
        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(p => p.Patient).ToListAsync();
        return new PageResult<Patient>
        {
            Count = totalCount,
            Results = items
        };
    }

    public async Task<PatientClinicPermission?> FindClinicPermissionByClinicIdAndPatientIdAsync(long clinicId, Guid patientId)
    {
        return await DbSet.Where(pcp => pcp.PatientId == patientId && pcp.ClinicId == clinicId).FirstOrDefaultAsync();
    }

    public async Task<PatientClinicPermission?> FindClinicPermissionByClinicIdAsync(long clinicId)
    {
        return await DbSet.Where(pcp => pcp.ClinicId == clinicId).FirstOrDefaultAsync();
    }
}