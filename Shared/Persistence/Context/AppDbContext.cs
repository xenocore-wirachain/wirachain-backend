using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Shared.Extensions.Builder;
using wirachain_backend.Shared.Persistence.Configuration;
using wirachain_backend.Shared.Persistence.Seeding;

namespace wirachain_backend.Shared.Persistence.Context;

public class AppDbContext : DbContext
{
    public DbSet<Clinic> Clinics { get; set; }
    public DbSet<Person> People { get; set; }
    
    public AppDbContext(DbContextOptions options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        
        // Clinics
        modelBuilder
            .SetClinicTableAttributes()
            .SetPeopleTableAttributes()
            .SetPeopleRelations();
        
        // Seeding
        modelBuilder
            .ApplyConfiguration(new ClinicSeeding())
            .ApplyConfiguration(new PeopleSeeding());
        
        // Convert to snake case.
        modelBuilder.ConvertAllToSnakeCase();
    }
    
}