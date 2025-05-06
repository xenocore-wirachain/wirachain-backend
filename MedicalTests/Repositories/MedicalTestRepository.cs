using Microsoft.EntityFrameworkCore;
using wirachain_backend.MedicalTests.Domain.Models;
using wirachain_backend.MedicalTests.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.MedicalTests.Repositories;

public class MedicalTestRepository(AppDbContext context) : BaseRepository<MedicalTest, long>(context), IMedicalTestRepository
{
    public async Task<IEnumerable<MedicalTest>> ListAllAsync()
    {
        return await DbSet.ToListAsync();
    }
    
}