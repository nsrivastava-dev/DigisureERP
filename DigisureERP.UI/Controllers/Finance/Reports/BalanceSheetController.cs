using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 29 Oct 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Reports;

[Authorize]
[Module("Finance")]
[Route("finance/reports/balancesheet/[action]")]
public class BalanceSheetController : Controller
{
    private readonly FinanceApiClient _api;
    public BalanceSheetController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index(string? asOnDate = null, string? prevAsOnDate = null)
    {
        ViewData["Title"] = "Balance Sheet";
        var today = DateTime.Today;
        ViewBag.AsOnDate     = asOnDate     ?? new DateTime(today.Year, 3, 31).ToString("yyyy-MM-dd");
        ViewBag.PrevAsOnDate = prevAsOnDate ?? new DateTime(today.Year - 1, 3, 31).ToString("yyyy-MM-dd");
        return View("~/Views/Finance/Reports/BalanceSheet/Index.cshtml");
    }
    #endregion

    #region GetData
    [HttpGet]
    public async Task<IActionResult> GetData(DateTime asOnDate, DateTime? prevAsOnDate = null)
    {
        try
        {
            var result = await _api.GetBalanceSheetFaceAsync(asOnDate, prevAsOnDate);
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion
}
