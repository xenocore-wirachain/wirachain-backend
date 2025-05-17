using System.Net.Mime;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using wirachain_backend.MedicalConsultations.Application.Commands;
using wirachain_backend.MedicalConsultations.Application.Requests.Create;
using wirachain_backend.MedicalConsultations.Domain.Services;
using wirachain_backend.MedicalConsultations.Domain.Services.Communication;

namespace wirachain_backend.MedicalConsultations.Api.Rest.Controllers;

[ApiController]
[Route("api/v0/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Medical consultations 🚀")]
public class MedicalConsultationsController(IMedicalConsultationService medicalConsultationService, IMapper mapper)
    : ControllerBase
{
    [HttpPost("patient/{patientId:guid}/doctor/{doctorId:guid}/clinic/{clinicId:long}")]
    public async Task<IActionResult> BookMedicalConsultationAsync(CreateMedicalConsultationRequest request,
        Guid patientId, Guid doctorId, long clinicId)
    {
        var command = mapper.Map<CreateMedicalConsultationRequest, CreateMedicalConsultationCommand>(request);
        await medicalConsultationService.BookMedicalConsultationAsync(command, doctorId, patientId, clinicId);
        return Ok(new { message = "Medical consultation booked" });
    }
}