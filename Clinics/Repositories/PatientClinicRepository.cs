using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.Clinics.Repositories;

public class PatientClinicRepository(AppDbContext context) : BaseRepository<PatientClinic, Guid>(context), IPatientClinicRepository
{
    
}