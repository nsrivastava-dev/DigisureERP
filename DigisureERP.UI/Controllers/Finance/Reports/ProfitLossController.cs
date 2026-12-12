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
[Route("finance/reports/profitloss/[action]")]
public class ProfitLossController : Controller
{
    private readonly FinanceApiClient _api;
    public ProfitLossController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index(string? fromDate = null, string? toDate = null,
                               string? prevFromDate = null, string? prevToDate = null)
    {
        ViewData["Title"] = "Profit & Loss";
        var today = DateTime.Today;
        var fyStart   = new DateTime(today.Month >= 4 ? today.Year : today.Year - 1, 4, 1);
        var fyEnd     = fyStart.AddYears(1).AddDays(-1);
        ViewBag.FromDate     = fromDate     ?? fyStart.ToString("yyyy-MM-dd");
        ViewBag.ToDate       = toDate       ?? fyEnd.ToString("yyyy-MM-dd");
        ViewBag.PrevFromDate = prevFromDate ?? fyStart.AddYears(-1).ToString("yyyy-MM-dd");
        ViewBag.PrevToDate   = prevToDate   ?? fyEnd.AddYears(-1).ToString("yyyy-MM-dd");
        return View("~/Views/Finance/Reports/ProfitLoss/Index.cshtml");
    }
    #endregion

    #region GetData
    [HttpGet]
    public async Task<IActionResult> GetData(DateTime fromDate, DateTime toDate,
                                             DateTime? prevFromDate = null, DateTime? prevToDate = null)
    {
        try
        {
            var result = await _api.GetProfitLossFaceAsync(fromDate, toDate, prevFromDate, prevToDate);
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion
}
