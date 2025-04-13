using wirachain_backend.Clinics.Domain.Repositories;
using wirachain_backend.Clinics.Domain.Services;
using wirachain_backend.Clinics.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;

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
        if(existingClinic is null)
            return new ClinicResponse("Clinic not found");
        return new ClinicResponse(existingClinic);
    }

    public Task<ClinicResponse> RemoveAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<ClinicResponse> AddAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<ClinicResponse> UpdateAsync(long id)
    {
        throw new NotImplementedException();
    }
}