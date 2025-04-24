using AutoMapper;
using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Auth.Resources.Create;
using wirachain_backend.Auth.Resources.Update;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Resources.Create;
using wirachain_backend.Clinics.Resources.Request;
using wirachain_backend.Clinics.Resources.Update;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Doctors.Resources.Create;
using wirachain_backend.Doctors.Resources.Request;
using wirachain_backend.Doctors.Resources.Show;
using wirachain_backend.Doctors.Resources.Update;

namespace wirachain_backend.Mapping;

public class ResourceToModelProfile : Profile
{
    public ResourceToModelProfile()
    {
        // Clinic
        CreateMap<CreateClinicResource, Clinic>();
        CreateMap<UpdateClinicResource, Clinic>();

        // Doctor
        CreateMap<CreateDoctorResource, CreateDoctorRequest>()
            .ForMember(request => request.Email, expression => expression.MapFrom(resource => resource.User.Email))
            .ForMember(request => request.Password,
                expression => expression.MapFrom(resource => resource.User.Password))
            .ForMember(request => request.Phone, expression => expression.MapFrom(resource => resource.User.Phone));
        CreateMap<UpdateDoctorResource, Doctor>();

        // ClinicAdministrator
        CreateMap<CreateClinicAdministratorResource, CreateClinicAdministratorRequest>()
            .ForMember(request => request.Email, expression => expression.MapFrom(resource => resource.User.Email))
            .ForMember(request => request.Password,
                expression => expression.MapFrom(resource => resource.User.Password))
            .ForMember(request => request.Phone, expression => expression.MapFrom(resource => resource.User.Phone));
        CreateMap<UpdateClinicAdministratorResource, ClinicAdministrator>();

        // User
        CreateMap<CreateUserResource, User>();
        CreateMap<UpdateUserResource, User>();
    }
}