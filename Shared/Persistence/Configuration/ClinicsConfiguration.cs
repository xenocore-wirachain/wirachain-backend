using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;

namespace wirachain_backend.Shared.Persistence.Configuration;

public static partial class AppDbContextConfiguration
{
    public static ModelBuilder SetClinicTableAttributes(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Clinic>().ToTable("Clinics");
        modelBuilder.Entity<Clinic>().HasKey(c => c.Id);
        // modelBuilder.Entity<Clinic>().Property(c => c.Id).IsRequired();
        // modelBuilder.Entity<Clinic>().Property(c => c.Address);
        modelBuilder.Entity<Clinic>().Property(c => c.Ruc);
        modelBuilder.Entity<Clinic>().Property(c => c.Name);
        
        return modelBuilder;
    }
}