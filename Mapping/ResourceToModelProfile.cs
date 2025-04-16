using AutoMapper;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Resources.Create;
using wirachain_backend.Clinics.Resources.Update;

namespace wirachain_backend.Mapping;

public class ResourceToModelProfile : Profile
{
    public ResourceToModelProfile()
    {
        // Clinic
        CreateMap<CreateClinicResource, Clinic>();
        CreateMap<UpdateClinicResource, Clinic>();
    }
}