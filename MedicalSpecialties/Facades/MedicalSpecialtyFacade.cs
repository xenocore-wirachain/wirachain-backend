using wirachain_backend.MedicalSpecialties.Application.Commands.Create;
using wirachain_backend.MedicalSpecialties.Application.Commands.Update;
using wirachain_backend.MedicalSpecialties.Domain.Facades;
using wirachain_backend.MedicalSpecialties.Domain.Model;

namespace wirachain_backend.MedicalSpecialties.Facades;

public class MedicalSpecialtyFacade : IMedicalSpecialtyFacade
{
    public MedicalSpecialty BuildMedicalSpecialtyFromCommand(CreateMedicalSpecialtyCommand command)
    {
        throw new NotImplementedException();
    }

    public void UpdateMedicalSpecialtyFromCommand(MedicalSpecialty medicalSpecialty, UpdateMedicalSpecialtyCommand command)
    {
        throw new NotImplementedException();
    }
}