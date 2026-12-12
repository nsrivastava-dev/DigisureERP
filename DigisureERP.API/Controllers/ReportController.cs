using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.Services;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    //[HasPermission(PermissionCodes.ManageReports)]
    public class ReportController : ControllerBase
    {
        private readonly ReportService _service;

        public ReportController(ReportService service) => _service = service;

        [HttpPost("AccountMasterListReport")]
        //[RequiresPermission(PermissionCodes.ManageReports, PermissionOp.View)]
        public async Task<IActionResult> GetAccountMasterListReport([FromBody] Request_Report_AccountMasterListDto dto)
       => Ok(await _service.GetAccountMasterListReportAsync(dto));

        #region TrialBalance
        [HttpPost("TrialBalanceReport")]
        //[RequiresPermission(PermissionCodes.ManageReports, PermissionOp.View)]
        public async Task<IActionResult> TrialBalanceReport([FromBody] Request_Report_TrialBalanceDto dto)
       => Ok(await _service.GetTrialBalanceReportAsync(dto));
        #endregion
    }
}
