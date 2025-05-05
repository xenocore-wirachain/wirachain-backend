using wirachain_backend.Patients.Application.Commands.Create;
using wirachain_backend.Patients.Application.Commands.Update;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Patients.Domain.Services.Communication;

namespace wirachain_backend.Patients.Domain.Services;

public interface IPatientService
{
    Task<PatientResponse> FindAsync(Guid id);
    Task<PatientResponse> AddAsync(CreatePatientCommand command);
    Task<PatientResponse> UpdateAsync(Guid id, UpdatePatientCommand command);
    Task<PatientResponse> RemoveAsync(Guid id);
}