using System.Security.Claims;
using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
//[HasPermission(PermissionCodes.ManageGreetings)]
[Authorize]
public class GreetingsController : ControllerBase
{
    private readonly GreetingService _service;

    public GreetingsController(GreetingService service) => _service = service;

    [HttpGet]
    //[RequiresPermission(PermissionCodes.ManageGreetings, PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpPost]
    //[RequiresPermission(PermissionCodes.ManageGreetings, PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateGreetingDto dto)
    {
        var createdBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
        var result = await _service.CreateAsync(dto, createdBy);
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }
}
