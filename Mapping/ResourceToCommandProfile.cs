using AutoMapper;
using wirachain_backend.Auth.Application.Commands;
using wirachain_backend.Auth.Application.Commands.Update;
using wirachain_backend.Auth.Application.Requests.Update;
using wirachain_backend.Auth.Resources.Create;
using wirachain_backend.Doctors.Application.Requests.Update;
using wirachain_backend.Patients.Application.Commands.Create;
using wirachain_backend.Patients.Application.Commands.Update;
using wirachain_backend.Patients.Application.Requests.Create;
using wirachain_backend.Patients.Application.Requests.Update;

namespace wirachain_backend.Mapping;

public class ResourceToCommandProfile : Profile
{
    public ResourceToCommandProfile()
    {
        // Doctor
        CreateMap<UpdateDoctorRequest, UpdateUserCommand>();

        // User
        CreateMap<UpdateUserRequest, UpdateUserCommand>();
        CreateMap<CreateUserRequest, CreateUserCommand>();
        
        // Patient
        CreateMap<UpdatePatientRequest, UpdatePatientCommand>();
        CreateMap<CreatePatientRequest, CreatePatientCommand>();
    }
}