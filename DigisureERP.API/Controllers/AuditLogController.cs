using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers;

[ApiController]
[Route("api/audit-log")]
//[HasPermission(PermissionCodes.ManageAuditLog)]
[Authorize]
public class AuditLogController : ControllerBase
{
    private readonly AuditLogService _service;

    public AuditLogController(AuditLogService service) => _service = service;

    [HttpGet]
    //[RequiresPermission(PermissionCodes.ManageAuditLog, PermissionOp.View)]
    public async Task<IActionResult> GetPaged([FromQuery] AuditLogQueryDto query)
        => Ok(await _service.GetPagedAsync(query));

    [HttpGet("{id:long}/details")]
    //[RequiresPermission(PermissionCodes.ManageAuditLog, PermissionOp.View)]
    public async Task<IActionResult> GetDetails(long id)
        => Ok(await _service.GetDetailsAsync(id));

    [HttpGet("tables")]
    //[RequiresPermission(PermissionCodes.ManageAuditLog, PermissionOp.View)]
    public async Task<IActionResult> GetTableNames()
        => Ok(await _service.GetTableNamesAsync());

    [HttpGet("users")]
    //[RequiresPermission(PermissionCodes.ManageAuditLog, PermissionOp.View)]
    public async Task<IActionResult> GetUserNames()
        => Ok(await _service.GetUserNamesAsync());
}
