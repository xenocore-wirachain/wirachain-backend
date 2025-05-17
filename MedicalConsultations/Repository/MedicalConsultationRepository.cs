using wirachain_backend.MedicalConsultations.Domain.Models;
using wirachain_backend.MedicalConsultations.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.MedicalConsultations.Repository;

public class MedicalConsultationRepository(AppDbContext context) : BaseRepository<MedicalConsultation, Guid>(context), IMedicalConsultationRepository
{
    
}