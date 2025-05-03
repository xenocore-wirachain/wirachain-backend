using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Clinics.Domain.Services;
using wirachain_backend.Clinics.Domain.Services.Communication;
using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Auth.Domain.Services.Communication;
using wirachain_backend.Auth.Resources.Patch;
using wirachain_backend.Clinics.Resources.Request;
using wirachain_backend.Doctors.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Clinics.Services;

public class ClinicAdministratorService(
    IUnitOfWork unitOfWork,
    IClinicAdministratorRepository clinicAdministratorRepository)
    : IClinicAdministratorService
{
    public async Task<PageResult<ClinicAdministrator>> ListByPageAsync(int pageIndex, int pageSize,
        string? searchTerm = "")
    {
        return await clinicAdministratorRepository.ListByPageAsync(pageIndex, pageSize, searchTerm!);
    }

    public async Task<ClinicAdministratorResponse> FindAsync(Guid id)
    {
        var existingAdmin = await clinicAdministratorRepository.FindAsync(id);
        if (existingAdmin == null)
            return new ClinicAdministratorResponse("Admin not found");
        return new ClinicAdministratorResponse(existingAdmin);
    }

    public async Task<ClinicAdministratorResponse> RemoveAsync(Guid id)
    {
        try
        {
            var existingAdmin = await clinicAdministratorRepository.FindAsync(id);
            if (existingAdmin == null)
                throw new ApplicationException("Admin not found");

            await unitOfWork.BeginTransactionAsync();

            clinicAdministratorRepository.Remove(existingAdmin);

            await unitOfWork.CommitTransactionAsync();
            return new ClinicAdministratorResponse(existingAdmin);
        }
        catch (Exception e)
        {
            return new ClinicAdministratorResponse(e.Message);
        }
    }

    public async Task<ClinicAdministratorResponse> AddAsync(CreateClinicAdministratorRequest admin)
    {
        try
        {
            var existingAdmin = await clinicAdministratorRepository.FindByEmailAsync(admin.Email);
            if (existingAdmin != null)
                throw new ApplicationException("Admin with this email already exists");

            await unitOfWork.BeginTransactionAsync();

            // Generating New Admin
            var newAdmin = new ClinicAdministrator
            {
                FirstName = admin.FirstName,
                LastName = admin.LastName,
                Gender = admin.Gender,
                User = new User
                {
                    Email = admin.Email,
                    HashedPassword = BCrypt.Net.BCrypt.HashPassword(admin.Password),
                    Phone = admin.Phone,
                    Name = admin.FirstName + " " + admin.LastName,
                    Type = admin.Type,
                }
            };

            await clinicAdministratorRepository.AddAsync(newAdmin);

            await unitOfWork.CommitTransactionAsync();
            return new ClinicAdministratorResponse(newAdmin);
        }
        catch (Exception e)
        {
            return new ClinicAdministratorResponse(e.Message);
        }
    }

    public async Task<ClinicAdministratorResponse> UpdateAsync(Guid id, ClinicAdministrator admin)
    {
        try
        {
            var existingAdmin = await clinicAdministratorRepository.FindAsync(id);
            if (existingAdmin == null)
                throw new KeyNotFoundException("Doctor not found");

            existingAdmin.User.Email = admin.User.Email;
            existingAdmin.User.Name = admin.FirstName + " " + admin.LastName;
            existingAdmin.FirstName = admin.FirstName;
            existingAdmin.LastName = admin.LastName;
            existingAdmin.UpdatedAt = DateTime.Now;
            existingAdmin.Gender = admin.Gender;

            await unitOfWork.BeginTransactionAsync();

            clinicAdministratorRepository.Update(existingAdmin);

            await unitOfWork.CommitTransactionAsync();
            return new ClinicAdministratorResponse(existingAdmin);
        }
        catch (Exception e)
        {
            return new ClinicAdministratorResponse(e.Message);
        }
    }

    public async Task ChangePasswordAsync(Guid id, PatchPasswordResource patchPasswordResource)
    {
        var existingAdmin = await clinicAdministratorRepository.FindAsync(id);
        if (existingAdmin == null)
            throw new KeyNotFoundException("Admin not found");
        try
        {
            await unitOfWork.BeginTransactionAsync();
            existingAdmin.User.HashedPassword = BCrypt.Net.BCrypt.HashPassword(patchPasswordResource.Password);
            await unitOfWork.CommitTransactionAsync();
        }
        catch (Exception e)
        {
            await unitOfWork.RollbackTrasactionAsync();
            throw new ApplicationException($"Changes have not been saved. An error has occurred: {e.Message}");
        }
    }
}