using Microsoft.EntityFrameworkCore;
using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.Shared.Utils.Converters;

namespace wirachain_backend.Shared.Persistence.Configuration;

public static partial class AppDbContextConfiguration
{
    public static ModelBuilder SetUserTableAttributes(this ModelBuilder modelBuilder)
    {
        // Users
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<User>().HasKey(c => c.Id);
        modelBuilder.Entity<User>().Property(c => c.Phone);
        modelBuilder.Entity<User>().Property(c => c.Email);
        modelBuilder.Entity<User>().Property(c => c.HashedPassword);
        modelBuilder.Entity<User>().Property(c => c.Phone);
        modelBuilder.Entity<User>().Property(c => c.Name);
        modelBuilder.Entity<User>().Property(c => c.Type)
            .HasConversion<EnumConverter<UserType>>();
        
        return modelBuilder;
    }

    public static ModelBuilder SetUserRelations(this ModelBuilder modelBuilder)
    {
        // Clinic Administrator
        modelBuilder.Entity<User>()
            .HasOne(u => u.ClinicAdministrator)
            .WithOne(c => c.User)
            .HasForeignKey<AdministratorClinic>(c => c.UserId);
        
        // Doctor
        modelBuilder.Entity<User>()
            .HasOne(u => u.Doctor)
            .WithOne(d => d.User)
            .HasForeignKey<Doctor>(d => d.UserId);
        
        // Patient
        modelBuilder.Entity<User>()
            .HasOne(u => u.Patient)
            .WithOne(d => d.User)
            .HasForeignKey<Patient>(p => p.UserId);
        
        return modelBuilder;
    }
}