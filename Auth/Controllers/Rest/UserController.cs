using System.Net.Mime;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using wirachain_backend.Auth.Domain.Services;
using wirachain_backend.Auth.Resources.Requests;

namespace wirachain_backend.Auth.Controllers.Rest;

[ApiController]
[Route("api/v0/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Register and login")]
public class UserController :  ControllerBase
{
    private readonly IUserService userService;
    private readonly IMapper mapper;

    public UserController(IUserService userService, IMapper mapper)
    {
        this.userService = userService;
        this.mapper = mapper;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(RegisterRequest registerRequest)
    {
        var result = await userService.RegisterAsync(registerRequest);
        if(result.Success)
            return Ok(result.Data);
        return BadRequest(result.Message);
    }
    
}