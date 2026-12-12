using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.Services.HRMS.Activities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.HRMS.Activities
{
    [ApiController]
    [Route("api/hrms/activities/loanrecovery")]
    [Authorize]
    //[HasPermission("MANAGE_HRMS_LOAN_RECOVERY")]
    public class LoanRecoveryController : ControllerBase
    {
        private readonly LoanRecoveryService _service;
        public LoanRecoveryController(LoanRecoveryService service)
        {
            _service = service;
        }

        #region ReportPdf
        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf(string pageTitle = "Loan Recovery")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel(string pageTitle = "Loan Recovery")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion


        #region GetAll Loan Recovery
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_LOAN_RECOVERY", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        #endregion


        #region Add Loan Recovery

        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_LOAN_RECOVERY", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateLoanRecoveryDtos dto)
        {
            var response = await _service.AddAsync(dto);
            return Ok(response);
        }

        #endregion


        #region GetByIdEmployeeDetails

        [HttpGet("{LrNumber}/{LrInstall}")]
        //[RequiresPermission("MANAGE_HRMS_LOAN_RECOVERY", PermissionOp.View)]
        public async Task<IActionResult> GetById(int LrNumber, byte LrInstall)
        {
            var item = await _service.GetByIdAsync(LrNumber, LrInstall);
            return item is null ? NotFound() : Ok(item);
        }

        #endregion


        #region Delete Loan REcovery

        [HttpDelete("{LrNumber}/{LrInstall}")]
        //[RequiresPermission("MANAGE_HRMS_LOAN_RECOVERY", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(int LrNumber, byte LrInstall)
        {
            var result = await _service.DeleteAsync(LrNumber, LrInstall);
            return Ok(result);
        }

        #endregion


        #region Edit  Loan REcovery

        [HttpPost("{LrNumber}/{LrInstall}")]
        //[RequiresPermission("MANAGE_HRMS_LOAN_RECOVERY", PermissionOp.Edit)]
        public async Task<IActionResult> Update(int LrNumber, byte LrInstall, [FromBody] HRMS_UpdateLoanRecoveryDtos dto)
        {
            var result = await _service.UpdateAsync(LrNumber, LrInstall, dto);
            return Ok(result);
        }

        #endregion

    }
}
