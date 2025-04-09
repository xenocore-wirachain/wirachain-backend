using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;

namespace wirachain_backend.Shared.Persistence.Context;

public class AppDbContext : DbContext
{
    public DbSet<Clinic> Clinics { get; set; }
    
    public AppDbContext(DbContextOptions options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
    
}