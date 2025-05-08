using wirachain_backend.Doctors.Domain.Models;

namespace wirachain_backend.Doctors.Domain.Facade;

public interface IDoctorFacade
{
    Task AssignClinic(Doctor existingDoctor, long clinicId);
    Task UpdateFirstClinic(Doctor existingDoctor, long clinicId); // Temporary
    Task AddClinics(Doctor existingDoctor, IList<long> clinicIds);
    Task ReplaceClinics(Doctor existingDoctor, IList<long> clinicIds);
    Task AddSpecialties(Doctor doctor, IList<long> specialtyIds);
    Task ReplaceSpecialties(Doctor doctor, IList<long> specialtyIds);
}