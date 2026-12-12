using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Services.HRMS.Activities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.HRMS.Activities
{

    [ApiController]
    [Route("api/hrms/activities/employeeaccounts")]
    //[HasPermission("MANAGE_HRMS_EMP_ACCOUNTS")]
    [Authorize]

    public class EmployeeAccountsController : ControllerBase
    {

        private readonly EmployeeAccountsService _service;

        public EmployeeAccountsController(EmployeeAccountsService service)
        {
            _service = service;
        }


        #region ReportPdf
        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf(string pageTitle = "Employee Accounts")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel(string pageTitle = "Employee Accounts")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion


        #region GetAll
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_EMP_ACCOUNTS", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        #endregion


        #region AddEmployeeAccount

        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_EMP_ACCOUNTS", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_EmployeeAccountsDtos dto)
        {
            var response = await _service.AddAsync(dto);
            return Ok(response);

        }

        #endregion


        #region GetByIdEmployeeAccounts

        [HttpGet("{EaCode}/{EaSrNo}")]
        //[RequiresPermission("MANAGE_HRMS_EMP_ACCOUNTS", PermissionOp.View)]
        public async Task<IActionResult> GetById(string EaCode, byte EaSrNo)
        {
            var item = await _service.GetByIdAsync(EaCode, EaSrNo);

            return item is null ? NotFound() : Ok(item);
        }

        #endregion


        #region DeleteHRMSEmployeeAccounts

        [HttpDelete("{EaCode}/{EaSrNo}")]
        //[RequiresPermission("MANAGE_HRMS_EMP_ACCOUNTS", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(string EaCode, byte EaSrNo)
        {
            var result = await _service.DeleteAsync(EaCode, EaSrNo);

            return Ok(result);
        }

        #endregion


        #region EditEmployeeAccounts

        [HttpPost("{EaCode}/{EaSrNo}")]
        //[RequiresPermission("MANAGE_HRMS_EMP_ACCOUNTS", PermissionOp.Edit)]
        public async Task<IActionResult> Update(string EaCode, byte EaSrNo, [FromBody] UpdateHRMS_EmployeeAccountsDtos dto)
        {
            //await _service.UpdateAsync(EaCode, EaSrNo, dto);
            var result = await _service.UpdateAsync(EaCode, EaSrNo, dto);
            return Ok(result);
        }

        #endregion

    }
}
