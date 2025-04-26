using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.Clinics.Repositories;

public class ClinicRepository(AppDbContext context) : BaseRepository<Clinic, long>(context), IClinicRepository
{
    public async Task<PageResult<Clinic>> ListByPageAsync(int page = 1, int pageSize = 10, string searchTerm)
    {
        var query = DbSet.OrderBy(c => c.Id).Where(c => c.Ruc.Contains(searchTerm)).AsQueryable();
        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var pageResult = new PageResult<Clinic>
        {
            Count = totalCount,
            Results = items
        };
        return pageResult;
    }
}