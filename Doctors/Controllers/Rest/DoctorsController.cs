using System.Net.Mime;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Doctors.Domain.Services;
using wirachain_backend.Doctors.Domain.Services.Communication;
using wirachain_backend.Doctors.Resources.Create;
using wirachain_backend.Doctors.Resources.Request;
using wirachain_backend.Doctors.Resources.Show;
using wirachain_backend.Doctors.Resources.Update;
using wirachain_backend.Shared.Domain.Services.Communication;
using wirachain_backend.Shared.Extensions.Exceptions;

namespace wirachain_backend.Doctors.Controllers.Rest;

[ApiController]
[Route("api/v0/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Doctors CRUD 🚀")]
public class DoctorsController(IDoctorService doctorService, IMapper mapper) : ControllerBase
{
    [HttpGet("page")]
    public async Task<PageResult<Doctor>> FindByPageAsync([FromQuery] int pageIndex, [FromQuery] int pageSize, [FromQuery] string? searchTerm = "")
    {
        return await doctorService.FindByPageAsync(pageIndex, pageSize, searchTerm!);
    }


    [HttpGet("{doctorId:guid}")]
    public async Task<IActionResult> FindDoctorAsync(Guid doctorId)
    {
        var response = await doctorService.FindAsync(doctorId);
        if (!response.Success)
            return BadRequest(response);
        return Ok(mapper.Map<DoctorResource>(response.Data));
    }

    [HttpPost]
    public async Task<IActionResult> CreateDoctorAsync(CreateDoctorResource createDoctor)
    {
        var mappedDoctor = mapper.Map<CreateDoctorRequest>(createDoctor);
        var response = await doctorService.AddAsync(mappedDoctor);
        if (!response.Success)
            return BadRequest(response);
        return Ok(mapper.Map<DoctorResource>(response.Data));
    }

    [HttpPut("{doctorId:guid}")]
    public async Task<IActionResult> UpdateDoctorAsync([FromRoute(Name = "doctorId")] Guid doctorId,
        [FromBody] UpdateDoctorResource updateDoctor)
    {
        var mappedDoctor = mapper.Map<Doctor>(updateDoctor);
        var response = await doctorService.UpdateAsync(doctorId, mappedDoctor);
        if (!response.Success)
            return BadRequest(response);
        return Ok(mapper.Map<DoctorResource>(response.Data));
    }

    [HttpDelete("{doctorId:guid}")]
    public async Task<IActionResult> RemoveDoctorAsync(Guid doctorId)
    {
        var response = await doctorService.RemoveAsync(doctorId);
        if (!response.Success)
            return BadRequest(response);
        return Ok(mapper.Map<DoctorResource>(response.Data));
    }
}