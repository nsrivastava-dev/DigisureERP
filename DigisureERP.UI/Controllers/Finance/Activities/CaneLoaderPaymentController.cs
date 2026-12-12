using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/CaneLoaderPayment/[action]")]
public class CaneLoaderPaymentController : Controller
{
    private readonly DigisureERPApiClient _api;
    public CaneLoaderPaymentController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Loader Payment Import";
        return View("~/Views/Finance/Activities/CaneLoaderPayment/Index.cshtml");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fetch([FromBody] CaneLoaderFetchRequestDto dto)
    {
        try { return Json(await _api.CaneLoaderFetchAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] CaneLoaderPostRequestDto dto)
    {
        try { return Json(await _api.CaneLoaderPostAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }
}