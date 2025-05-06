using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Clinics.Repositories;
using wirachain_backend.Doctors.Domain.Facade;
using wirachain_backend.Doctors.Domain.Models;

namespace wirachain_backend.Doctors.Facade;

public class DoctorFacade(IClinicRepository clinicRepository, IDoctorClinicRepository doctorClinicRepository) : IDoctorFacade
{
    
    public async Task AssignClinic(Doctor existingDoctor, long clinicId)
    {
        var existingClinic = await clinicRepository.FindAsync(clinicId);
        if (existingClinic == null)
            throw new KeyNotFoundException("Clinic not found");
        existingDoctor.DoctorClinics.Add(new DoctorClinic
        {
            Clinic = existingClinic
        });
    }

    public async Task UpdateFirstClinic(Doctor existingDoctor, long clinicId)
    {
        var existingClinic = await clinicRepository.FindAsync(clinicId);
        if(existingClinic == null)
            throw new KeyNotFoundException("Clinic not found");
        // Validating if it has already a assigned clinic
        var existingDoctorClinics = await doctorClinicRepository.GetDoctorClinicsByDoctorId(existingDoctor.Id);
        var enumerable = existingDoctorClinics.ToList();
        var doctorClinics = existingDoctorClinics as DoctorClinic[] ?? enumerable.ToArray();
        Console.WriteLine(doctorClinics.Length);
        if(!doctorClinics.Any())
            await AssignClinic(existingDoctor, clinicId);
        enumerable.First().Clinic = existingClinic;
    }

    public async Task RemoveClinic()
    {
        var existingClinic = await clinicRepository.FindAsync(1);
    }

}