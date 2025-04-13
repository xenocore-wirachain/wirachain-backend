using AutoMapper;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Resources.Show;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.People.Resources.Show;

namespace wirachain_backend.Mapping;

public class ModelToResourceProfile : Profile
{
    public ModelToResourceProfile()
    {
        CreateMap<Clinic, ClinicResource>();
        CreateMap<Person, PersonResource>();
    }
}