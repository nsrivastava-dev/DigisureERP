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
    [Route("api/hrms/activities/employeedetails")]
    [Authorize]
    //[HasPermission("MANAGE_HRMS_EMPLOYEE_DETAILS")]

    public class EmployeeDetailsController : ControllerBase
    {
        private readonly EmployeeDetailsService _service;
        public EmployeeDetailsController(EmployeeDetailsService service)
        {
            _service = service;
        }

        #region ReportPdf
        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf(string pageTitle = "Employee Details")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel(string pageTitle = "Employee Details")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_DETAILS", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        #endregion


        #region AddEmployeeDetails

        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_DETAILS", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateEmpDetailsDto dto)
        {
            var response = await _service.CreateAsync(dto);
            return Ok(response);
        }

        #endregion


        #region GetByIdEmployeeDetails

        [HttpGet("{edCode}/{edSlHead}")]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_DETAILS", PermissionOp.View)]
        public async Task<IActionResult> GetById(string edCode, string edSlHead)
        {
            var item = await _service.GetByIdAsync(edCode, edSlHead);
            return item is null ? NotFound() : Ok(item);
        }

        #endregion


        #region DeleteHRMSEmployeeDetails

        [HttpDelete("{edCode}/{edSlHead}")]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_DETAILS", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(string edCode, string edSlHead)
        {
            var result = await _service.DeleteAsync(edCode, edSlHead);
            return Ok(result);
        }

        #endregion


        #region EditEmployeeDetails

        [HttpPost("{edCode}/{edSlHead}")]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_DETAILS", PermissionOp.Edit)]
        public async Task<IActionResult> Update(string edCode, string edSlHead, [FromBody] HRMS_UpdateEmpDetailsDto dto)
        {
            var result = await _service.UpdateAsync(edCode, edSlHead, dto);
            return Ok(result);
        }

        #endregion

    }
}
