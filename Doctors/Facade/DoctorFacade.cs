using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Doctors.Domain.Facade;
using wirachain_backend.Doctors.Domain.Models;

namespace wirachain_backend.Doctors.Facade;

public class DoctorFacade(IClinicRepository clinicRepository) : IDoctorFacade
{
    public async Task AssignClinic(Doctor existingDoctor, long clinicId)
    {
        var existingClinic = await clinicRepository.FindAsync(clinicId);
        if (existingClinic == null)
            throw new ApplicationException("Clinic not found");
        existingDoctor.DoctorClinics.Add(new DoctorClinic
        {
            Clinic = existingClinic
        });
    }
}