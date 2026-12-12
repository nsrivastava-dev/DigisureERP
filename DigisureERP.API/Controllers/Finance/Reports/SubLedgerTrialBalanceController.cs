using DigisureERP.API.Authorization;
using DigisureERP.Application.Services.Finance.Reports;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers===============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.API.Controllers.Finance.Reports;

[ApiController]
[Route("api/finance/reports/subledger")]
[Authorize]
//[HasPermission("MANAGE_FINANCE_SUBLEDGER_TRIAL")]
public class SubLedgerTrialBalanceController : ControllerBase
{
    private readonly SubLedgerTrialBalanceService _service;
    public SubLedgerTrialBalanceController(SubLedgerTrialBalanceService service) => _service = service;

    #region GetData
    [HttpGet("GetData")]
    //[RequiresPermission("MANAGE_FINANCE_SUBLEDGER_TRIAL", PermissionOp.View)]
    public async Task<IActionResult> GetData(
        [FromQuery] string ledgerCode,
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool showZeroBalances = false)
    {
        var result = await _service.GetSubLedgerTrialBalanceAsync(ledgerCode, fromDate, toDate, showZeroBalances);
        return Ok(result);
    }
    #endregion

    #region GetLedgers
    [HttpGet("GetLedgers")]
    //[RequiresPermission("MANAGE_FINANCE_SUBLEDGER_TRIAL", PermissionOp.View)]
    public async Task<IActionResult> GetLedgers()
    {
        var result = await _service.GetAvailableLedgersAsync();
        return Ok(new { success = true, data = result });
    }
    #endregion
}
