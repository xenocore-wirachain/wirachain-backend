using wirachain_backend.MedicalConsultations.Application.Commands;
using wirachain_backend.MedicalConsultations.Domain.Services.Communication;

namespace wirachain_backend.MedicalConsultations.Domain.Services;

public interface IMedicalConsultationService
{
    Task<MedicalConsultationResponse> BookMedicalConsultationAsync(CreateMedicalConsultationCommand command,
        Guid doctorId, Guid patientId, long clinicId);
}