using System.Net.Mime;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Swashbuckle.AspNetCore.Annotations;
using wirachain_backend.Patients.Application.Commands.Create;
using wirachain_backend.Patients.Application.Commands.Update;
using wirachain_backend.Patients.Application.Requests.Create;
using wirachain_backend.Patients.Application.Requests.Update;
using wirachain_backend.Patients.Application.Resources.Basic;
using wirachain_backend.Patients.Application.Resources.Show;
using wirachain_backend.Patients.Domain.Facade;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Patients.Domain.Services;
using wirachain_backend.Patients.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Services.Communication;

namespace wirachain_backend.Patients.Controllers.Rest;

[ApiController]
[Route("api/v0/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Patients Controller 🚀")]
public class PatientsController(IPatientService patientService, IMapper mapper) : ControllerBase
{
    [HttpGet("page")]
    public async Task<IActionResult> PagePatientBySearchTermAsync([FromQuery] int pageIndex, [FromQuery] int pageSize,
        [FromQuery] string? searchTerm = "")
    {
        return Ok(mapper.Map<PageResult<PatientResource>>(
            await patientService.PageBySearchTermAsync(pageIndex, pageSize, searchTerm!)));
    }

    [HttpGet("{patientId}")]
    public async Task<IActionResult> GetPatientByIdAsync(Guid patientId)
    {
        var result = await patientService.FindAsync(patientId);
        return Ok(mapper.Map<PatientResource>(result.Data));
    }

    [HttpGet("clinic/{clinicId:long}")]
    public async Task<PageResult<BasicPatientResource>> GetClinicByIdAsync(int pageIndex, int pageSize, long clinicId, string? searchTerm = "")
    {
        return mapper.Map<PageResult<Patient>, PageResult<BasicPatientResource>>(await patientService.PageByClinicIdAsync(pageIndex, pageSize, clinicId, searchTerm!));
    }

    [HttpPost]
    public async Task<IActionResult> CreatePatientAsync([FromBody] CreatePatientRequest patient)
    {
        var mappedPatient = mapper.Map<CreatePatientCommand>(patient);
        var result = await patientService.AddAsync(mappedPatient);
        return Ok(mapper.Map<PatientResource>(result.Data));
    }

    [HttpPut("{patientId}")]
    public async Task<IActionResult> UpdatePatientAsync(Guid patientId, [FromBody] UpdatePatientRequest patient)
    {
        var mappedPatient = mapper.Map<UpdatePatientCommand>(patient);
        var result = await patientService.UpdateAsync(patientId, mappedPatient);
        return Ok(mapper.Map<PatientResource>(result.Data));
    }

    [HttpDelete("{patientId}")]
    public async Task<IActionResult> DeletePatientAsync(Guid patientId)
    {
        var result = await patientService.RemoveAsync(patientId);
        return Ok(mapper.Map<PatientResource>(result.Data));
    }
    
    [HttpPost("{patientId:guid}/clinic/{clinicId:long}")]
    public async Task<IActionResult> AssignPatientToClinic(Guid patientId, long clinicId)
    {
        await patientService.GrantAccessToClinicAsync(patientId, clinicId);
        return Ok(new { Message = "Clinic is allowed to see your profile." });
    }

    [HttpDelete("{patientId:guid}/clinic/{clinicId:long}")]
    public async Task<IActionResult> RevokePatientToClinic(Guid patientId, long clinicId)
    {
        await patientService.RevokeAccessToClinicAsync(patientId, clinicId);
        return Ok(new { message = "Clinic is revoked from access."});
    }

}