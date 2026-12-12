using DigisureERP.Application.DTOs;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers;

[Authorize]
public class RolesController : Controller
{
    private readonly DigisureERPApiClient _api;

    public RolesController(DigisureERPApiClient api) => _api = api;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Permission Matrix";

        var roles       = await _api.GetRolesAsync() ?? [];
        var users       = await _api.GetUsersAsync() ?? [];
        var permissions = await _api.GetAllPermissionsAsync() ?? [];

        ViewBag.Roles       = System.Text.Json.JsonSerializer.Serialize(roles);
        ViewBag.Users       = System.Text.Json.JsonSerializer.Serialize(users);
        ViewBag.Permissions = System.Text.Json.JsonSerializer.Serialize(permissions);

        return View();
    }

    // ── Role target ────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetRolePermissions(int id)
        => Json(await _api.GetRolePermissionsByIdAsync(id));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPermissions(int id, [FromBody] SetRolePermissionsDto dto)
    {
        try
        {
            await _api.SetRolePermissionsAsync(id, dto);
            return Ok(new { message = "Permissions updated successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ── User target (per-user overrides) ───────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> GetUserPermissions(int id)
        => Json(await _api.GetUserPermissionsByIdAsync(id));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetUserPermissions(int id, [FromBody] SetRolePermissionsDto dto)
    {
        try
        {
            await _api.SetUserPermissionsAsync(id, dto);
            return Ok(new { message = "User permissions updated successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
