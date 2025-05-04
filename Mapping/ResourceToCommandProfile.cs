using AutoMapper;
using wirachain_backend.Auth.Application.Commands.Update;
using wirachain_backend.Auth.Application.Requests.Update;
using wirachain_backend.Doctors.Application.Requests.Update;

namespace wirachain_backend.Mapping;

public class ResourceToCommandProfile : Profile
{
    public ResourceToCommandProfile()
    {
        // Doctor
        CreateMap<UpdateDoctorRequest, UpdateUserCommand>();

        // User
        CreateMap<UpdateUserRequest, UpdateUserCommand>();
    }
}