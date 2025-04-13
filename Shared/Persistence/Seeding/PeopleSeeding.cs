using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.Shared.Persistence.Seeding;

public class PeopleSeeding : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasData(new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Birthday = DateTime.Now,
                Gender = Gender.Male
            },
            new Person
            {
                Id = 2,
                FirstName = "Jack",
                LastName = "Waller",
                Birthday = DateTime.Now,
                Gender = Gender.Female
            });
    }
}