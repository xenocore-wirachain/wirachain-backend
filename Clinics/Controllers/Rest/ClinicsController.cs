using System.Net.Mime;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Services;
using wirachain_backend.Clinics.Resources.Show;

namespace wirachain_backend.Clinics.Controllers.Rest;

[ApiController]
[Route("api/v0/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("CRUD Clinics")]
public class ClinicsController : ControllerBase
{
    private readonly IClinicService _clinicService;
    private readonly IMapper _mapper;

    public ClinicsController(IClinicService clinicService, IMapper mapper)
    {
        _clinicService = clinicService;
        _mapper = mapper;
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetClinicById([FromRoute] long id)
    {
        var result = await _clinicService.FindAsync(id);
        if (!result.Success)
            return BadRequest(result.Message);
        return Ok(_mapper.Map<Clinic, ClinicResource>(result.Data!));
    }
}