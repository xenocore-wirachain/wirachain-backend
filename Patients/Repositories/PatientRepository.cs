using Microsoft.EntityFrameworkCore;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Patients.Domain.Repositories;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.Patients.Repositories;

public class PatientRepository(AppDbContext context) : BaseRepository<Patient, Guid>(context), IPatientRepository
{
    public override async Task<Patient?> FindAsync(Guid id)
    {
        return await DbSet.Where(p => p.Id == id)
            .Include(p => p.User)
            .FirstOrDefaultAsync();
    }
}