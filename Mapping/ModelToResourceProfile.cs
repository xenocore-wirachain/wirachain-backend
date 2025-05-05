using AutoMapper;
using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Auth.Resources.Show;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Resources.Basic;
using wirachain_backend.Clinics.Resources.Create;
using wirachain_backend.Clinics.Resources.Show;
using wirachain_backend.Clinics.Resources.Update;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Doctors.Resources.Show;
using wirachain_backend.Patients.Application.Resources.Show;
using wirachain_backend.Patients.Domain.Models;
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
        CreateMap<Clinic, CreateClinicRequest>();
        CreateMap<Clinic, UpdateClinicRequest>();
        CreateMap<PageResult<Clinic>, PageResult<ClinicResource>>();
        
        // Person
        CreateMap<Person, PersonResource>();
        
        // Doctor
        CreateMap<Doctor, DoctorResource>();
        CreateMap<PageResult<Doctor>, PageResult<DoctorResource>>();
        
        // ClinicAdministrator
        CreateMap<AdministratorClinic, ClinicAdministratorResource>();
        CreateMap<AdministratorClinic, BasicClinicAdministratorResource>()
            .ForMember(resource => resource.Email, opt => opt.MapFrom(entity => entity.User.Email))
            .ForMember(resource => resource.Phone, opt => opt.MapFrom(entity => entity.User.Phone))
            .ForMember(resource => resource.UserId, opt => opt.MapFrom(entity => entity.User.Id));
        CreateMap<PageResult<AdministratorClinic>, PageResult<ClinicAdministratorResource>>();
        CreateMap<PageResult<AdministratorClinic>, PageResult<BasicClinicAdministratorResource>>();
        
        // User
        CreateMap<User, UserResource>();
        
        // Patient
        CreateMap<Patient, PatientResource>();
    }
}