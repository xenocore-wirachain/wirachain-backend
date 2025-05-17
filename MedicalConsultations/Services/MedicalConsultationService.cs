using wirachain_backend.MedicalConsultations.Application.Commands;
using wirachain_backend.MedicalConsultations.Domain.Facades;
using wirachain_backend.MedicalConsultations.Domain.Repositories;
using wirachain_backend.MedicalConsultations.Domain.Services;
using wirachain_backend.MedicalConsultations.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;

namespace wirachain_backend.MedicalConsultations.Services;

public class MedicalConsultationService(
    IUnitOfWork unitOfWork,
    IMedicalConsultationRepository medicalConsultationRepository,
    IMedicalConsultationFacade medicalConsultationFacade) : IMedicalConsultationService
{
    public async Task<MedicalConsultationResponse> BookMedicalConsultationAsync(
        CreateMedicalConsultationCommand command, Guid doctorId, Guid patientId,
        long clinicId)
    {
        try
        {
            await unitOfWork.BeginTransactionAsync();
            var medicalConsultation = medicalConsultationFacade.BuildMedicalConsultationFromCommand(command);
            await medicalConsultationFacade.BookMedicalConsultationAsync(medicalConsultation, doctorId, patientId,
                clinicId);
            await medicalConsultationRepository.AddAsync(medicalConsultation);
            await unitOfWork.CommitTransactionAsync();
            return new MedicalConsultationResponse(medicalConsultation);
        }
        catch (Exception e)
        {
            await unitOfWork.RollbackTrasactionAsync();
            throw new ApplicationException(e.Message);
        }
    }
}