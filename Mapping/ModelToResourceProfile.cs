using AutoMapper;
using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Auth.Resources.Show;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Resources.Create;
using wirachain_backend.Clinics.Resources.Show;
using wirachain_backend.Clinics.Resources.Update;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Doctors.Resources.Show;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.People.Resources.Show;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Mapping;

public class ModelToResourceProfile : Profile
{
    public ModelToResourceProfile()
    {
        // Clinic
        CreateMap<Clinic, ClinicResource>();
        CreateMap<Clinic, CreateClinicResource>();
        CreateMap<Clinic, UpdateClinicResource>();
        CreateMap<PageResult<Clinic>, PageResult<ClinicResource>>();
        
        // Person
        CreateMap<Person, PersonResource>();
        
        // Doctor
        CreateMap<Doctor, DoctorResource>();
        CreateMap<PageResult<Doctor>, PageResult<DoctorResource>>();
        
        // ClinicAdministrator
        CreateMap<ClinicAdministrator, ClinicAdministratorResource>();
        CreateMap<PageResult<ClinicAdministrator>, PageResult<ClinicAdministratorResource>>();
        
        // User
        CreateMap<User, UserResource>();
    }
}