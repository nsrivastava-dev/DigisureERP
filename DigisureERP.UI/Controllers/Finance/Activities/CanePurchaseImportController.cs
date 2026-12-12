using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers=================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 31 Oct 2026
//== Cane Purchase Import – fetch preview, confirm & post JV
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/CanePurchaseImport/[action]")]
public class CanePurchaseImportController : Controller
{
    private readonly DigisureERPApiClient _api;
    public CanePurchaseImportController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Cane Purchase Import";
        return View("~/Views/Finance/Activities/CanePurchaseImport/Index.cshtml");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fetch([FromBody] CanePurchaseFetchRequestDto dto)
    {
        try
        {
            var result = await _api.CanePurchaseFetchAsync(dto);
            return Json(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] CanePurchasePostRequestDto dto)
    {
        try
        {
            var result = await _api.CanePurchasePostAsync(dto);
            return Json(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}
