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
        }, new User {
            Id = new Guid("2b0d06a3-0ad7-422f-b482-a0c2b58c0716"),
            Name = "Nathan Jones",
            Email = "nathan.jones@example.com",
            Phone = "+6298731432",
            Type = UserType.Doctor,
            HashedPassword = BCrypt.Net.BCrypt.HashPassword("1234")
        }, new User {
            Id = new Guid("362b79cc-fc06-4300-87ef-623e94ce7865"),
            Name = "Nathan Jack",
            Email = "nathan.Jack@example.com",
            Phone = "+6198231432",
            Type = UserType.Patient,
            HashedPassword = BCrypt.Net.BCrypt.HashPassword("1234")
        },
        new User {
            Id = new Guid("07b72623-c691-4ecb-b7cf-fbea997acb8e"),
            Name = "Leonardo Grau",
            Email = "leonardo.grau@outlook.com",
            Phone = "+6198231432",
            Type = UserType.ClinicAdministrator,
            HashedPassword = BCrypt.Net.BCrypt.HashPassword("1234")
        });
    }
}