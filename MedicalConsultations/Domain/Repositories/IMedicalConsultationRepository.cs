using wirachain_backend.MedicalConsultations.Domain.Models;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.MedicalConsultations.Domain.Repositories;

public interface IMedicalConsultationRepository : IBaseRepository<MedicalConsultation, Guid>
{
    Task<PageResult<MedicalConsultation>> PageByDoctorIdAndClinicIdAsync(Guid doctorId, long clinicId);
    Task<PageResult<MedicalConsultation>> PageByPatientIdAsync(Guid patientId);
}