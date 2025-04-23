using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.Shared.Persistence.Seeding;

public class UserSeeding : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasData(new User
        {
            Id = new Guid("2d3e4f5a-6b7c-8d9e-0f1a-2b3c4d5e6f7a"),
            Name = "John Doe",
            Email = "john.doe@example.com",
            Phone = "+3598765432",
            Type = UserType.ClinicAdministrator,
            HashedPassword = BCrypt.Net.BCrypt.HashPassword("1234")
        });
    }
}