using System.Security.Claims;
using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
//[HasPermission(PermissionCodes.ManageUsers)]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly UserService _service;
    private readonly EmailTemplateService _emailTemplates;
    private readonly IConfiguration _config;

    public UsersController(UserService service, EmailTemplateService emailTemplates, IConfiguration config)
    {
        _service = service;
        _emailTemplates = emailTemplates;
        _config = config;
    }

    [HttpGet]
    //[RequiresPermission(PermissionCodes.ManageUsers, PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpPost]
    //[RequiresPermission(PermissionCodes.ManageUsers, PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var createdBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
        var result = await _service.CreateAsync(dto, createdBy);

        var portalUrl = _config["Portal:BaseUrl"] ?? "https://localhost:7061";
        //await _emailTemplates.QueueAsync(dto.Email, dto.FullName, "user-welcome", new()
        //{
        //    ["RECIPIENT_NAME"] = dto.FullName,
        //    ["USER_EMAIL"] = dto.Email,
        //    ["TEMP_PASSWORD"] = dto.Password,
        //    ["PORTAL_URL"] = portalUrl
        //});

        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpPost("{id}")]
    //[RequiresPermission(PermissionCodes.ManageUsers, PermissionOp.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        var updatedBy = User.FindFirstValue(ClaimTypes.Name) ?? "System";
        await _service.UpdateAsync(id, dto, updatedBy);
        return NoContent();
    }

    // ── Per-user permission overrides (Admin matrix, User target) ──────────────

    [HttpGet("{id:int}/permissions")]
    //[RequiresPermission(PermissionCodes.ManageUsers, PermissionOp.View)]
    public async Task<IActionResult> GetPermissions(int id)
        => Ok(await _service.GetUserPermissionsAsync(id));

    [HttpPost("{id:int}/permissions")]
    //[RequiresPermission(PermissionCodes.ManageUsers, PermissionOp.Edit)]
    public async Task<IActionResult> SetPermissions(int id, [FromBody] SetRolePermissionsDto dto)
    {
        await _service.SetUserPermissionsAsync(id, dto.Permissions);
        return NoContent();
    }

    // Added by Jaya Srivastava 28 Sept 2026
    [HttpGet("data-periods")]
    //[RequiresPermission(PermissionCodes.ManageUsers, PermissionOp.View)]
    public async Task<IActionResult> GetDataPeriods()
    => Ok(await _service.GetDataPeriodsAsync());

    [HttpGet("PasswordResetRequest")]
   // [RequiresPermission(PermissionCodes.ManagePasswordResetRequest, PermissionOp.View)]
    public async Task<IActionResult> GetAllPasswordResetRequest()
       => Ok(await _service.GetAllPasswordResetRequestAsync());

    [HttpGet("financial-year-list")]
    //[RequiresPermission(PermissionCodes.ManageUsers, PermissionOp.View)]
    public async Task<IActionResult> GetFinancialYearList()
   => Ok(await _service.GetFinancialYearListAsync());
}
