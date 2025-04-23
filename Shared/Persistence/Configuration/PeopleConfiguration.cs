using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.Shared.Utils.Converters;


namespace wirachain_backend.Shared.Persistence.Configuration;

public static partial class AppDbContextConfiguration
{
    public static ModelBuilder SetPeopleTableAttributes(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>().ToTable("People");
        modelBuilder.Entity<Person>().HasKey(c => c.Id);
        modelBuilder.Entity<Person>().Property(c => c.FirstName);
        modelBuilder.Entity<Person>().Property(c => c.LastName);
        modelBuilder.Entity<Person>().Property(c => c.Gender)
            .HasConversion<EnumConverter<Gender>>();
        modelBuilder.Entity<Person>().Property(c => c.DateOfBirth);

        return modelBuilder;
    }

    public static ModelBuilder SetPeopleRelations(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>()
            .HasMany(p => p.Identifiers)
            .WithOne(i => i.Person)
            .HasForeignKey(i => i.PersonId);
        return modelBuilder;
    }
}