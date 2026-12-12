using System.Security.Claims;
using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers;

[ApiController]
[Route("api/email-events")]
//[HasPermission(PermissionCodes.ManageEmailEvents)]
[Authorize]
public class EmailEventsController : ControllerBase
{
    private readonly EmailEventsService _service;

    public EmailEventsController(EmailEventsService service) => _service = service;

    [HttpGet]
    //[RequiresPermission(PermissionCodes.ManageEmailEvents, PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{key}")]
   // [RequiresPermission(PermissionCodes.ManageEmailEvents, PermissionOp.View)]
    public async Task<IActionResult> GetByKey(string key)
        => Ok(await _service.GetByKeyAsync(key));

    [HttpPost("{key}")]
    //[RequiresPermission(PermissionCodes.ManageEmailEvents, PermissionOp.Edit)]
    public async Task<IActionResult> Update(string key, [FromBody] UpdateEmailEventsDto dto)
    {
        var updatedBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
        await _service.UpdateAsync(key, dto);
        return NoContent();
    }
}
