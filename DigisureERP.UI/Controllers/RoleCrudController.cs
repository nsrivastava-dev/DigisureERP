using DigisureERP.Application.DTOs;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers;

[Authorize]
public class RoleCrudController : Controller
{
    private readonly DigisureERPApiClient _api;

    public RoleCrudController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Roles";
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetRolesAsync() ?? [];
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateRoleDto dto)
    {
        try { return Ok(await _api.CreateRoleAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleDto dto)
    {
        try { await _api.UpdateRoleAsync(id, dto); return Ok(); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
