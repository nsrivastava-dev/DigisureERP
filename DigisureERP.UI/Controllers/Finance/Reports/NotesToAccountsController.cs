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
[Route("finance/reports/notestoaccounts/[action]")]
public class NotesToAccountsController : Controller
{
    private readonly FinanceApiClient _api;
    public NotesToAccountsController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index(string? asOnDate = null)
    {
        ViewData["Title"] = "Notes to Accounts";
        var today = DateTime.Today;
        ViewBag.AsOnDate = asOnDate
            ?? new DateTime(today.Month >= 4 ? today.Year : today.Year - 1, 3, 31).ToString("yyyy-MM-dd");
        return View("~/Views/Finance/Reports/NotesToAccounts/Index.cshtml");
    }
    #endregion

    #region GetData
    [HttpGet]
    public async Task<IActionResult> GetData(
        DateTime  asOnDate,
        DateTime? fromDate     = null,
        DateTime? toDate       = null,
        DateTime? prevAsOnDate = null,
        DateTime? prevFromDate = null,
        DateTime? prevToDate   = null)
    {
        try
        {
            var result = await _api.GetNotesToAccountsAsync(
                asOnDate, fromDate, toDate, prevAsOnDate, prevFromDate, prevToDate);
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion
}
