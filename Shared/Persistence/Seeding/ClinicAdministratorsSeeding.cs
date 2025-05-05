using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using wirachain_backend.Clinics.Domain.Models;

namespace wirachain_backend.Shared.Persistence.Seeding;

public class ClinicAdministratorsSeeding : IEntityTypeConfiguration<AdministratorClinic>
{
    public void Configure(EntityTypeBuilder<AdministratorClinic> builder)
    {
        builder.HasData(new AdministratorClinic
        {
            Id = new Guid("550e8400-e29b-41d4-a716-446655440000"),
            FirstName = "John",
            LastName = "Doe",
            UserId = new Guid("2d3e4f5a-6b7c-8d9e-0f1a-2b3c4d5e6f7a"),
        });
    }
}