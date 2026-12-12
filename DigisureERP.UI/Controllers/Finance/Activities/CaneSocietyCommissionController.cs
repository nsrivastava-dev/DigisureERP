using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/CaneSocietyCommission/[action]")]
public class CaneSocietyCommissionController : Controller
{
    private readonly DigisureERPApiClient _api;
    public CaneSocietyCommissionController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Society Commission Import";
        return View("~/Views/Finance/Activities/CaneSocietyCommission/Index.cshtml");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fetch([FromBody] CaneSocietyCommissionFetchRequestDto dto)
    {
        try { return Json(await _api.CaneSocComFetchAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] CaneSocietyCommissionPostRequestDto dto)
    {
        try { return Json(await _api.CaneSocComPostAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }
}