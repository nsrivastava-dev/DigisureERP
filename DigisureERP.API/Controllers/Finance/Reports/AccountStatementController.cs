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
[Route("api/finance/reports/accountstatement")]
[Authorize]
//[HasPermission("MANAGE_FINANCE_ACCOUNT_STATEMENT")]
public class AccountStatementController : ControllerBase
{
    private readonly AccountStatementService _service;
    public AccountStatementController(AccountStatementService service) => _service = service;

    #region GetData
    [HttpGet("GetData")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_STATEMENT", PermissionOp.View)]
    public async Task<IActionResult> GetData(
        [FromQuery] string accountCode,
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate,
        [FromQuery] bool onlyPosted = false,
        [FromQuery] bool showContra = true)
    {
        var result = await _service.GetAccountStatementAsync(accountCode, fromDate, toDate, onlyPosted, showContra);
        return Ok(result);
    }
    #endregion

    #region GetAccounts
    [HttpGet("GetAccounts")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_STATEMENT", PermissionOp.View)]
    public async Task<IActionResult> GetAccounts([FromQuery] string? searchTerm = null)
    {
        var result = await _service.GetAccountsListAsync(searchTerm);
        return Ok(new { success = true, data = result });
    }
    #endregion
}
