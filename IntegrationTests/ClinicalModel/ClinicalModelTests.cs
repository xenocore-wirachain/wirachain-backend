using AutoMapper;
using Microsoft.EntityFrameworkCore;
using wirachain_backend.Clinics.Application.Commands.Create;
using wirachain_backend.Clinics.Application.Requests.Create;
using wirachain_backend.Doctors.Application.Commands.Create;
using wirachain_backend.Doctors.Application.Requests.Create;
using wirachain_backend.Mapping;
using wirachain_backend.MedicalConsultations.Application.Commands.Create;
using wirachain_backend.MedicalConsultations.Application.Requests.Create;
using wirachain_backend.MedicalConsultations.Application.Resources.Show;
using wirachain_backend.MedicalConsultations.Facades;
using wirachain_backend.Security.Application.Requests.Create;
using wirachain_backend.Shared.Persistence.Context;
using Xunit;

namespace wirachain_backend.IntegrationTests.ClinicalModel;

public class ClinicalModelTests
{
    [Fact]
    public void PrescriptionItemsAreIncludedInConsultationAndMappedBack()
    {
        var facade = new MedicalConsultationFacade(null!, null!, null!, null!, null!);
        var consultation = facade.BuildMedicalConsultationFromCommand(new CreateMedicalConsultationCommand
        {
            PrescriptionItems = new List<PrescriptionItemRequest>
            {
                new() { Medication = "Ejemplo", Dose = "1", Route = "oral", Frequency = "diaria", Duration = "3 días" }
            }
        });
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<ModelToResourceProfile>()).CreateMapper();
        var result = mapper.Map<MedicalConsultationResource>(consultation);

        Assert.Single(result.PrescriptionItems);
        Assert.Equal("Ejemplo", result.PrescriptionItems[0].Medication);
    }

    [Fact]
    public void EmptyPrescriptionIsNotCreated()
    {
        var facade = new MedicalConsultationFacade(null!, null!, null!, null!, null!);
        Assert.Null(facade.BuildMedicalConsultationFromCommand(new CreateMedicalConsultationCommand()).Prescription);
    }

    [Fact]
    public void IdentifiersFlowFromRequestsToCommands()
    {
        var mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ResourceToCommandProfile>();
            cfg.AddProfile<ResourceToModelProfile>();
        }).CreateMapper();
        var clinic = mapper.Map<CreateClinicCommand>(new CreateClinicRequest { IpressCode = "0001" });
        var doctor = mapper.Map<CreateDoctorCommand>(new CreateDoctorRequest
        {
            MedicalRegistrationNumber = "123",
            AccessCredentials = new CreateAccessCredentialsRequest()
        });

        Assert.Equal("0001", clinic.IpressCode);
        Assert.Equal("123", doctor.MedicalRegistrationNumber);
    }

    [Fact]
    public void DatabaseModelContainsPrescriptionAndIdentifiers()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySQL("server=localhost;database=wirachain;user=root;password=unused")
            .Options;
        using var context = new AppDbContext(options);
        var sql = context.Database.GenerateCreateScript();
        Assert.Contains("prescriptions", sql);
        Assert.Contains("prescription_items", sql);
        Assert.Contains("medical_registration_number", sql);
        Assert.Contains("ipress_code", sql);
    }
}
