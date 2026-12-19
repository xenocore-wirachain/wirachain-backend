using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using wirachain_backend.Clinics.Domain.Models;

namespace wirachain_backend.Shared.Persistence.Seeding;

public class ClinicSeeding : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.HasData(
            new Clinic
            {
                Id = 1,
                Name = "Clínica Miraflores",
                Address = "Av. Larco 123, Miraflores, Lima",
                Ruc = "20123456789",
                AdministratorId = new Guid("550e8400-e29b-41d4-a716-446655440000"),
            },
            new Clinic
            {
                Id = 2,
                Name = "Laboratorio VitalLab",
                Address = "Jr. Pumacahua 456, San Isidro, Lima",
                Ruc = "20123456790",
                AdministratorId = new Guid("550e8400-e29b-41d4-a716-446655440000"),
            },
            new Clinic
            {
                Id = 3,
                Name = "Hospital La Victoria",
                Address = "Av. México 789, La Victoria, Lima",
                Ruc = "20123456791",
                AdministratorId = new Guid("550e8400-e29b-41d4-a716-446655440000"),
            });
    }
}