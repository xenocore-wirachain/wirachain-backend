using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Patients.Application.Commands.Create;
using wirachain_backend.Patients.Application.Commands.Update;
using wirachain_backend.Patients.Domain.Facade;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;

namespace wirachain_backend.Patients.Facades;

public class PatientFacade(
    IClinicRepository clinicRepository,
    IPatientClinicPermissionRepository patientClinicPermissionRepository) : IPatientFacade
{
    public void UpdatePatientFromCommand(Patient existingPatient, UpdatePatientCommand command)
    {
        existingPatient.FirstName = command.FirstName;
        existingPatient.LastName = command.LastName;
        existingPatient.DateOfBirth = command.DateOfBirth;
        existingPatient.Gender = command.Gender;
        existingPatient.User.Name = command.FirstName + " " + command.LastName;
        existingPatient.User.Email = command.User.Email;
        existingPatient.UpdatedAt = DateTime.Now;
    }

    public Patient BuildPatientFromCommand(CreatePatientCommand command)
    {
        var newPatient = new Patient
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            DateOfBirth = command.DateOfBirth,
            Gender = command.Gender,
            UpdatedAt = DateTime.Now,
            User = new User
            {
                Email = command.User.Email,
                Name = command.FirstName + " " + command.LastName,
                Phone = command.User.Phone,
                HashedPassword = BCrypt.Net.BCrypt.HashPassword(command.User.Password),
                Type = UserType.Patient
            }
        };
        return newPatient;
    }

    public async Task GrantAccessToClinicAsync(Patient patient, long clinicId)
    {
        var existingClient = await clinicRepository.FindAsync(clinicId);
        if (existingClient is null)
            throw new KeyNotFoundException($"Clinic with id {clinicId} does not exist");
        
        // var existingClinicPermission = await patientClinicPermissionRepository.
        
        var existingPatientClinicPermission =
            await patientClinicPermissionRepository.FindClinicPermissionByClinicIdAndPatientIdAsync(clinicId, patient.Id);
        if (existingPatientClinicPermission is not null)
        {
            existingPatientClinicPermission.IsActive = true;
            existingPatientClinicPermission.IsRequired = false;
            return;
        }

        patient.PatientClinicPermissions.Add(new PatientClinicPermission
        {
            Clinic = existingClient,
            IsRequired = false, // Just when doctors requires it.
            IsActive = true
        });
    }

    public async Task RevokeAccessToClinicAsync(Patient patient, long clinicId)
    {
        var existingClient = await clinicRepository.FindAsync(clinicId);
        if (existingClient is null)
            throw new KeyNotFoundException($"Clinic with id {clinicId} does not exist");
        var existingPatientClinicPermission =
            await patientClinicPermissionRepository.FindClinicPermissionByClinicIdAndPatientIdAsync(clinicId, patient.Id);
        if (existingPatientClinicPermission is null)
            throw new KeyNotFoundException($"Clinic with id {clinicId} does not exist");
        
        patientClinicPermissionRepository.Remove(existingPatientClinicPermission);
    }
}