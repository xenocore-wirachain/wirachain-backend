using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.Clinics.Repositories;

//  Guid -> DoctorId
//  long -> ClinicId
public interface IDoctorClinicRepository : IBaseRepository<DoctorClinic, (Guid, long)>
{
    Task<IEnumerable<DoctorClinic>> GetDoctorClinicsByDoctorId(Guid doctorId);
    Task<IEnumerable<DoctorClinic>> GetDoctorClinicsByClinicId(long clinicId);
}