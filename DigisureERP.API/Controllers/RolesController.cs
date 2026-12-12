using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DigisureERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
//[HasPermission(PermissionCodes.ManageRoles)]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly RoleService _service;

    public RolesController(RoleService service) => _service = service;

    // ── Role CRUD ────────────────────────────────────────────────────────────

    [HttpGet]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.View)]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateRoleDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:int}")]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }

    // ── Permissions catalogue ────────────────────────────────────────────────

    [HttpGet("permissions")]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.View)]
    public async Task<IActionResult> GetAllPermissions()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _service.GetAllPermissionsAsync(userId));
    }

    [HttpGet("{id:int}/permissions")]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.View)]
    public async Task<IActionResult> GetRolePermissions(int id)
        => Ok(await _service.GetRolePermissionsAsync(id));

    [HttpPost("permissions/assign")]
   // [RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.Edit)]
    public async Task<IActionResult> AssignPermission([FromBody] AssignPermissionDto dto)
    {
        await _service.AssignPermissionAsync(dto.RoleId, dto.PermissionId);
        return NoContent();
    }

    [HttpDelete("{roleId:int}/permissions/{permissionId:int}")]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.Edit)]
    public async Task<IActionResult> RemovePermission(int roleId, int permissionId)
    {
        await _service.RemovePermissionAsync(roleId, permissionId);
        return NoContent();
    }

    /// <summary>
    /// Atomically replaces every permission grant for role <paramref name="id"/>.
    /// A module omitted or with all flags false is revoked.
    /// </summary>
    [HttpPost("{id:int}/permissions")]
    //[RequiresPermission(PermissionCodes.ManageRoles, PermissionOp.Edit)]
    public async Task<IActionResult> SetPermissions(int id, [FromBody] SetRolePermissionsDto dto)
    {
        await _service.SetPermissionsAsync(id, dto.Permissions);
        return NoContent();
    }
}
