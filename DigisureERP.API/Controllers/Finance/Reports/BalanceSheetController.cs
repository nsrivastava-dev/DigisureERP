using DigisureERP.API.Authorization;
using DigisureERP.Application.Services.Finance.Reports;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers===============================
//== AUTHOR NAME : Raja
//== CREATE DATE : 29 Oct 2026
//============================================================================
namespace DigisureERP.API.Controllers.Finance.Reports;

[ApiController]
[Route("api/finance/reports/balancesheet")]
[Authorize]
//[HasPermission("MANAGE_FINANCE_BALANCE_SHEET")]
public class BalanceSheetController : ControllerBase
{
    private readonly BalanceSheetService _service;
    public BalanceSheetController(BalanceSheetService service) => _service = service;

    [HttpGet("GetFace")]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.View)]
    public async Task<IActionResult> GetFace(
        [FromQuery] DateTime  asOnDate,
        [FromQuery] DateTime? prevAsOnDate = null)
    {
        var result = await _service.GetFaceAsync(asOnDate, prevAsOnDate);
        return Ok(result);
    }
}
