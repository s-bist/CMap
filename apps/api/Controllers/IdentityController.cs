using Microsoft.AspNetCore.Mvc;
using Cmap.IdentityLogic.Interfaces;
using Cmap.IdentityLogic.DTOs;

namespace Cmap.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IdentityController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public IdentityController(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    [HttpPost("clients")]
    public async Task<IActionResult> CreateClient([FromBody] CreateClientRequestDto dto)
    {
        var result = await _identityService.CreateClientAsync(dto);
        return Ok(result);
    }

    [HttpPost("competencies")]
    public async Task<IActionResult> CreateCompetency([FromBody] CreateCompetencyRequestDto dto)
    {
        var result = await _identityService.CreateCompetencyAsync(dto);
        return Ok(result);
    }

    [HttpPost("roles")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequestDto dto)
    {
        var result = await _identityService.CreateRoleAsync(dto);
        return Ok(result);
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequestDto dto)
    {
        var result = await _identityService.CreateUserAsync(dto);
        return Ok(result);
    }

    // --- Mapping Endpoints ---

    [HttpPost("map-competency-role")]
    public async Task<IActionResult> MapCompetencyToRole([FromBody] MapCompetencyToRoleRequestDto dto)
    {
        var success = await _identityService.MapCompetencyToRoleAsync(dto);
        return success ? Ok(new { Message = "Competency mapped to Role successfully" }) : BadRequest();
    }

    [HttpPost("map-user-role")]
    public async Task<IActionResult> MapUserToRole([FromBody] MapUserToRoleRequestDto dto)
    {
        var success = await _identityService.MapUserToRoleAsync(dto);
        return success ? Ok(new { Message = "User mapped to Role successfully" }) : BadRequest();
    }
}