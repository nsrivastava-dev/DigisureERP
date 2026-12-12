using DigisureERP.Application.DTOs;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers;

[Authorize]
public class AuditLogController : Controller
{
    private readonly DigisureERPApiClient _api;

    public AuditLogController(DigisureERPApiClient api) => _api = api;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Audit Log";
        var tables = await _api.GetAuditTableNamesAsync() ?? [];
        var users  = await _api.GetAuditUserNamesAsync()  ?? [];
        ViewBag.Tables = System.Text.Json.JsonSerializer.Serialize(tables);
        ViewBag.Users  = System.Text.Json.JsonSerializer.Serialize(users);
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetLogs([FromQuery] AuditLogQueryDto query)
    {
        try   { return Json(await _api.GetAuditLogsAsync(query)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpGet]
    public async Task<IActionResult> GetDetails(long id)
    {
        try   { return Json(await _api.GetAuditLogDetailsAsync(id)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
