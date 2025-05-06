using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.MedicalTests.Domain.Models;
using wirachain_backend.MedicalTests.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.MedicalTests.Repositories;

public class MedicalTestClinicRepository(AppDbContext context) : BaseRepository<MedicalTestClinic, Guid>(context), IMedicalTestClinicRepository 
{
    public async Task<IEnumerable<MedicalTest>> ListAllByClinicAdministratorIdAsync(Guid clinicAdministratorId)
    {
        return await DbSet
            .Include(mc => mc.Clinic)
            .ThenInclude(c => c.ClinicAdministrator)
            .Where(mc => mc.Clinic.ClinicAdministrator.Id == clinicAdministratorId)
            .Include(mc => mc.MedicalTest)
            .Select(mc => mc.MedicalTest)
            .ToListAsync();
    }
}