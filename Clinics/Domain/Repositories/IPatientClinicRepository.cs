using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.Clinics.Domain.Repositories;

public interface IPatientClinicRepository : IBaseRepository<PatientClinic, Guid>
{
    
}