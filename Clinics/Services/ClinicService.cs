using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Clinics.Domain.Services;
using wirachain_backend.Clinics.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;
using wirachain_backend.Shared.Extensions.Exceptions;

namespace wirachain_backend.Clinics.Services;

public class ClinicService : IClinicService
{
    private readonly IClinicRepository _clinicRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ClinicService(IClinicRepository clinicRepository, IUnitOfWork unitOfWork)
    {
        _clinicRepository = clinicRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ClinicResponse> FindAsync(long id)
    {
        var existingClinic = await _clinicRepository.FindAsync(id);
        if (existingClinic is null)
            return new ClinicResponse("Clinic not found");
        return new ClinicResponse(existingClinic);
    }

    public async Task<ClinicResponse> RemoveAsync(long id)
    {
        try
        {
            var existingClinic = await _clinicRepository.FindAsync(id);
            if (existingClinic is null)
                throw new NotFoundException("Clinic not found", 404);

            await _unitOfWork.BeginTransactionAsync();
            _clinicRepository.Remove(existingClinic);
            await _unitOfWork.CommitTransactionAsync();
            return new ClinicResponse(existingClinic);
        }
        catch (NotFoundException e)
        {
            await _unitOfWork.RollbackTrasactionAsync();
            return new ClinicResponse(e.Message);
        }
        catch (Exception e)
        {
            await _unitOfWork.RollbackTrasactionAsync();
            return new ClinicResponse(e.Message);
        }
    }

    public async Task<ClinicResponse> AddAsync(Clinic newClinic)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();
            await _clinicRepository.AddAsync(newClinic);
            await _unitOfWork.CommitTransactionAsync();
            return new ClinicResponse(newClinic);
        }
        catch (Exception e)
        {
            await _unitOfWork.RollbackTrasactionAsync();
            return new ClinicResponse($"Not handled error: {e.Message}");
        }
    }

    public async Task<ClinicResponse> UpdateAsync(long id, Clinic updateClinic)
    {
        try
        {
            var existingClinic = await _clinicRepository.FindAsync(id);
            if (existingClinic is null)
                throw new NotFoundException("Clinic not found", 404);
            await _unitOfWork.BeginTransactionAsync();

            // Updating
            existingClinic.Address = updateClinic.Address;
            existingClinic.Name = updateClinic.Name;
            existingClinic.Ruc = updateClinic.Ruc;
            _clinicRepository.Update(existingClinic);
            await _unitOfWork.CommitTransactionAsync();
            return new ClinicResponse(existingClinic);
        }
        catch (Exception e)
        {
            await _unitOfWork.RollbackTrasactionAsync();
            return new ClinicResponse($"Not handled error: {e.Message}");
        }
    }

    public async Task<PageResult<Clinic>> ListByPageAsync(int pageIndex, int pageSize, string searchTerm)
    {
        return await _clinicRepository.ListByPageAsync(pageIndex, pageSize, searchTerm);
    }

    public async Task<PageResult<Clinic>> PageByAdminIdAsync(int pageIndex, int pageSize, string searchTerm,Guid adminId)
    {
        return await _clinicRepository.PageByAdminIdAsync(pageIndex, pageSize, searchTerm, adminId);
    }
}