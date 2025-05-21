using Microsoft.EntityFrameworkCore;
using wirachain_backend.MedicalConsultations.Domain.Models;
using wirachain_backend.MedicalConsultations.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.MedicalConsultations.Repository;

public class MedicalConsultationRepository(AppDbContext context)
    : BaseRepository<MedicalConsultation, Guid>(context), IMedicalConsultationRepository
{
    public async override Task<MedicalConsultation?> FindAsync(Guid id)
    {
        return await DbSet.Where(consultation => consultation.Id == id)
            .Include(consultation => consultation.Patient)
            .Include(c => c.Clinic)
            .Include(c => c.DoctorInCharge)
            .FirstOrDefaultAsync();
    }

    public async Task<PageResult<MedicalConsultation>> PageByDoctorIdAndClinicIdAsync(Guid doctorId, long clinicId)
    {
        var query = DbSet
            .Where(consultation => consultation.DoctorInChargeId == doctorId && consultation.ClinicId == clinicId)
            .OrderByDescending(consultation => consultation.ConsultationDate)
            .AsQueryable();
        
        var totalCount = await query.CountAsync();
        var items = await query.ToListAsync();
        return new PageResult<MedicalConsultation>()
        {
            Count = totalCount,
            Results = items
        };
    }

    public async Task<PageResult<MedicalConsultation>> PageByPatientIdAsync(Guid patientId)
    {
        var query = DbSet
            .Where(consultation => consultation.PatientId == patientId)
            .OrderByDescending(consultation => consultation.ConsultationDate)
            .AsQueryable();
        
        var totalCount = await query.CountAsync();
        var items = await query.ToListAsync();
        return new PageResult<MedicalConsultation>()
        {
            Count = totalCount,
            Results = items
        };
    }
}