using Microsoft.EntityFrameworkCore;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.Shared.Utils.Converters;

namespace wirachain_backend.Shared.Persistence.Configuration;

public static partial class AppDbContextConfiguration
{
    public static ModelBuilder SetDoctorsTableAttributes(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>().ToTable("Doctors");
        modelBuilder.Entity<Doctor>().Property(c => c.FirstName);
        modelBuilder.Entity<Doctor>().Property(c => c.LastName);
        modelBuilder.Entity<Doctor>().Property(c => c.Gender)
            .HasConversion<EnumConverter<Gender>>();
        modelBuilder.Entity<Doctor>().Property(c => c.DateOfBirth);

        return modelBuilder;
    }

    public static ModelBuilder SetDoctorsRelations(this ModelBuilder modelBuilder)
    {
        return modelBuilder;
    }
}