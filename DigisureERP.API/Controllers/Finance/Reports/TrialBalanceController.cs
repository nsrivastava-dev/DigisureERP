using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Finance.Reports;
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
[Route("api/finance/reports/trialbalance")]
[Authorize]
//[HasPermission("MANAGE_FINANCE_TRIAL_BALANCE")]
public class TrialBalanceController : ControllerBase
{
    private readonly TrialBalanceService _service;
    public TrialBalanceController(TrialBalanceService service) => _service = service;

    #region GetTrialBalance
    [HttpGet("GetData")]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_BALANCE", PermissionOp.View)]
    public async Task<IActionResult> GetData([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] bool showZeroBalances = true)
    {
        var result = await _service.GetTrialBalanceAsync(fromDate, toDate, showZeroBalances);
        return Ok(result);
    }
    #endregion

    #region GetLeafGroups
    [HttpGet("GetLeafGroups")]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_BALANCE", PermissionOp.View)]
    public async Task<IActionResult> GetLeafGroups()
    {
        var result = await _service.GetLeafGroupsAsync();
        return Ok(new { success = true, data = result });
    }
    #endregion

    #region GetAccounts
    [HttpGet("GetAccounts")]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_BALANCE", PermissionOp.View)]
    public async Task<IActionResult> GetAccounts(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] bool unassignedOnly = false)
    {
        var from = fromDate ?? new DateTime(DateTime.Today.Year, 4, 1);
        var to   = toDate   ?? DateTime.Today;
        var result = await _service.GetAccountMappingListAsync(from, to, unassignedOnly);
        return Ok(new { success = true, data = result });
    }
    #endregion

    #region AssignGroup
    [HttpPost("AssignGroup")]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_BALANCE", PermissionOp.Edit)]
    public async Task<IActionResult> AssignGroup([FromBody] Finance_AssignGroupRequest request)
    {
        var result = await _service.AssignGroupAsync(request.AccountCodes, request.GroupCode);
        return Ok(result);
    }
    #endregion
}
