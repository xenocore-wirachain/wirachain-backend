using System.Net.Mime;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Clinics.Domain.Services;
using wirachain_backend.Clinics.Resources.Show;
using wirachain_backend.People.Domain.Models;
using wirachain_backend.People.Domain.Services;
using wirachain_backend.People.Resources.Show;

namespace wirachain_backend.People.Controllers.Rest;

[ApiController]
[Route("api/v0/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("CRUD Clinics")]
public class PersonsController : ControllerBase
{
    private readonly IPersonService _personService;
    private readonly IMapper _mapper;

    public PersonsController(IPersonService personService, IMapper mapper)
    {
        _personService = personService;
        _mapper = mapper;
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetClinicById([FromRoute] long id)
    {
        var result = await _personService.FindAsync(id);
        if (!result.Success)
            return BadRequest(result.Message);
        return Ok(_mapper.Map<Person, PersonResource>(result.Data!));
    }
}