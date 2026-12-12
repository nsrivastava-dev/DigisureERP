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
[Route("api/finance/reports/profitloss")]
[Authorize]
//[HasPermission("MANAGE_FINANCE_PROFIT_LOSS")]
public class ProfitLossController : ControllerBase
{
    private readonly ProfitLossService _service;
    public ProfitLossController(ProfitLossService service) => _service = service;

    [HttpGet("GetFace")]
    //[RequiresPermission("MANAGE_FINANCE_PROFIT_LOSS", PermissionOp.View)]
    public async Task<IActionResult> GetFace(
        [FromQuery] DateTime  fromDate,
        [FromQuery] DateTime  toDate,
        [FromQuery] DateTime? prevFromDate = null,
        [FromQuery] DateTime? prevToDate   = null)
    {
        var result = await _service.GetFaceAsync(fromDate, toDate, prevFromDate, prevToDate);
        return Ok(result);
    }
}
