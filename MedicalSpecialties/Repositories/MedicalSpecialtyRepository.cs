using wirachain_backend.MedicalSpecialties.Domain.Model;
using wirachain_backend.MedicalSpecialties.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.MedicalSpecialties.Repositories;

public class MedicalSpecialtyRepository(AppDbContext context) : BaseRepository<MedicalSpecialty, long>(context), IMedicalSpecialtyRepository
{
    
}