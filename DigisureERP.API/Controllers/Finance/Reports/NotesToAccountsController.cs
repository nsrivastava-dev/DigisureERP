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
[Route("api/finance/reports/notestoaccounts")]
[Authorize]
//[HasPermission("MANAGE_FINANCE_NOTES_TO_ACCOUNTS")]
public class NotesToAccountsController : ControllerBase
{
    private readonly NotesToAccountsService _service;
    public NotesToAccountsController(NotesToAccountsService service) => _service = service;

    [HttpGet("GetReport")]
    //[RequiresPermission("MANAGE_FINANCE_NOTES_TO_ACCOUNTS", PermissionOp.View)]
    public async Task<IActionResult> GetReport(
        [FromQuery] DateTime  asOnDate,
        [FromQuery] DateTime? fromDate     = null,
        [FromQuery] DateTime? toDate       = null,
        [FromQuery] DateTime? prevAsOnDate = null,
        [FromQuery] DateTime? prevFromDate = null,
        [FromQuery] DateTime? prevToDate   = null)
    {
        var result = await _service.GetReportAsync(asOnDate, fromDate, toDate, prevAsOnDate, prevFromDate, prevToDate);
        return Ok(result);
    }
}
