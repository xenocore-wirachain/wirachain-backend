using AutoMapper;
using wirachain_backend.MedicalConsultations.Application.Commands;
using wirachain_backend.MedicalConsultations.Application.Commands.Create;
using wirachain_backend.MedicalConsultations.Application.Resources.Basic;
using wirachain_backend.MedicalConsultations.Application.Resources.Show;
using wirachain_backend.MedicalConsultations.Domain.Facades;
using wirachain_backend.MedicalConsultations.Domain.Models;
using wirachain_backend.MedicalConsultations.Domain.Repositories;
using wirachain_backend.MedicalConsultations.Domain.Services;
using wirachain_backend.MedicalConsultations.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.MedicalConsultations.Services;

public class MedicalConsultationService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IMedicalConsultationRepository medicalConsultationRepository,
    IMedicalConsultationFacade medicalConsultationFacade) : IMedicalConsultationService
{
    public async Task<ClinicStatisticsResource> GetClinicStatisticsAsync(long clinicId)
    {
        var consultations = await medicalConsultationRepository.ListSummaryByClinicIdAsync(clinicId);
        var now = DateTime.Now;
        var lastMonthStart = now.AddDays(-30);
        var previousMonthStart = now.AddDays(-60);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        var lastMonthCount = consultations.Count(c => c.CheckInDateTime > lastMonthStart && c.CheckInDateTime <= now);
        var previousMonthCount =
            consultations.Count(c => c.CheckInDateTime > previousMonthStart && c.CheckInDateTime <= lastMonthStart);
        var lastMonthAverage = lastMonthCount / 30.0;
        var previousMonthAverage = previousMonthCount / 30.0;

        var byPatient = consultations.GroupBy(c => c.PatientId).ToList();

        return new ClinicStatisticsResource
        {
            AverageDailyAttendanceLastMonth = Math.Round(lastMonthAverage, 2),
            AverageDailyAttendancePreviousMonth = Math.Round(previousMonthAverage, 2),
            AttendanceGrowthPercentage = previousMonthCount == 0
                ? null
                : Math.Round((lastMonthAverage - previousMonthAverage) / previousMonthAverage * 100, 1),
            NewPatientsThisMonth = byPatient.Count(g => g.Min(c => c.CheckInDateTime) >= monthStart),
            ConsultationsThisMonth = consultations.Count(c => c.CheckInDateTime >= monthStart),
            AverageVisitsPerPatient = byPatient.Count == 0
                ? 0
                : Math.Round((double)consultations.Count / byPatient.Count, 2),
            TopDiagnoses = consultations
                .Where(c => !string.IsNullOrWhiteSpace(c.Diagnosis))
                .GroupBy(c => c.Diagnosis.Trim().ToLower())
                .Select(g => new DiagnosisCountResource { Diagnosis = g.First().Diagnosis.Trim(), Count = g.Count() })
                .OrderByDescending(d => d.Count)
                .Take(5)
                .ToList()
        };
    }

    public async Task<MedicalConsultationResource> FindAsync(Guid consultationId)
    {
        var existingMedicalConsultation = await medicalConsultationRepository.FindAsync(consultationId);
        if (existingMedicalConsultation == null)
            throw new KeyNotFoundException($"Medical consultation ID {consultationId} not found");
        return mapper.Map<MedicalConsultationResource>(existingMedicalConsultation);
    }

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
            await medicalConsultationFacade.AddAdditionalMedicalTests(medicalConsultation, command.MedicalTestIds);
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

    public async Task<PageResult<BasicMedicalConsultationResource>> PageByDoctorIdAndClinicIdAsync(int pageIndex,
        int pageSize, Guid doctorId, long clinicId, string searchTerm)
    {
        return mapper.Map<PageResult<BasicMedicalConsultationResource>>(
            await medicalConsultationRepository.PageByDoctorIdAndClinicIdAsync(pageIndex, pageSize, doctorId, clinicId,
                searchTerm));
    }

    public async Task<PageResult<BasicMedicalConsultationResource>> PageByPatientIdAsync(int pageIndex, int pageSize,
        Guid patientId, string searchTerm)
    {
        return mapper.Map<PageResult<BasicMedicalConsultationResource>>(
            await medicalConsultationRepository.PageByPatientIdAsync(pageIndex, pageSize, patientId, searchTerm));
    }

    public async Task<PageResult<BasicMedicalConsultationResource>> PageByClinicAdministratorIdAsync(int pageIndex, int pageSize,
        Guid clinicAdministratorId, string searchTerm)
    {
        return mapper.Map<PageResult<MedicalConsultation>, PageResult<BasicMedicalConsultationResource>>(
            await medicalConsultationRepository.PageByClinicAdministratorIdAsync(pageIndex, pageSize, clinicAdministratorId, searchTerm));
    }

}