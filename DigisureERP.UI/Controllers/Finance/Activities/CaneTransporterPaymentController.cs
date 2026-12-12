using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/CaneTransporterPayment/[action]")]
public class CaneTransporterPaymentController : Controller
{
    private readonly DigisureERPApiClient _api;
    public CaneTransporterPaymentController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Transporter Payment Import";
        return View("~/Views/Finance/Activities/CaneTransporterPayment/Index.cshtml");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fetch([FromBody] CaneTransporterFetchRequestDto dto)
    {
        try { return Json(await _api.CaneTransporterFetchAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] CaneTransporterPostRequestDto dto)
    {
        try { return Json(await _api.CaneTransporterPostAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
    }
}