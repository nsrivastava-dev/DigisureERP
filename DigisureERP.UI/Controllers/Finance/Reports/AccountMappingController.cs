using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Reports;
[Authorize]
[Module("Finance")]
[Route("finance/reports/accountmapping/[action]")]
public class AccountMappingController : Controller
{
    private readonly FinanceApiClient _api;
    public AccountMappingController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Account Head Grouping & Assignment";
        return View("~/Views/finance/reports/accountmapping/Index.cshtml");
    }
    #endregion

    #region GetLeafGroups
    [HttpGet]
    public async Task<IActionResult> GetLeafGroups()
    {
        try
        {
            var result = await _api.GetTrialGroupLeafGroupsAsync();
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion

    #region GetAccounts
    [HttpGet]
    public async Task<IActionResult> GetAccounts(DateTime? fromDate, DateTime? toDate, bool unassignedOnly = false)
    {
        try
        {
            var from = fromDate ?? new DateTime(DateTime.Today.Year, 4, 1);
            var to   = toDate   ?? DateTime.Today;
            var result = await _api.GetAccountMappingListAsync(from, to, unassignedOnly);
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion

    #region AssignGroup
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignGroup([FromBody] Finance_AssignGroupRequest request)
    {
        try
        {
            var result = await _api.AssignTrialGroupAsync(request);
            return Json(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion
}
