using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.Clinics.Repositories;

public class ClinicAdministratorRepository(AppDbContext context)
    : BaseRepository<AdministratorClinic, Guid>(context), IClinicAdministratorRepository
{
    public override async Task<AdministratorClinic?> FindAsync(Guid id)
    {
        return await DbSet.Where(c => c.Id == id).Include(admin => admin.User).FirstOrDefaultAsync();
    }

    public async Task<AdministratorClinic?> FindByEmailAsync(string email)
    {
        return await DbSet.Where(administrator => administrator.User.Email == email).FirstOrDefaultAsync();
    }

    public async Task<PageResult<AdministratorClinic>> ListByPageAsync(int pageIndex, int pageSize,
        string searchTerm)
    {
        var query = DbSet
            .Where(administrator => administrator.FirstName.Contains(searchTerm) ||
                                    administrator.LastName.Contains(searchTerm))
            .Include(administrator => administrator.User)
            .OrderBy(a => a.Id)
            .AsQueryable();

        var totalCount = await query.CountAsync();
        var items = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

        var pageResult = new PageResult<AdministratorClinic>
        {
            Count = totalCount,
            Results = items,
        };

        return pageResult;
    }
}