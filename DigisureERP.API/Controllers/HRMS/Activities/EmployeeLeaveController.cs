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
    [Route("api/hrms/activities/employeeleave")]
    //[HasPermission("MANAGE_HRMS_EMPLOYEE_LEAVE")]
    [Authorize]
    public class EmployeeLeaveController : ControllerBase
    {
        private readonly EmployeeLeaveService _service;
        public EmployeeLeaveController(EmployeeLeaveService service)
        {
            _service = service;
        }

        #region ReportPdf
        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf(string pageTitle = "Employee Leave")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion

        #region ReportExcel
        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel(string pageTitle = "Employee Leave")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_LEAVE", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        #endregion

        #region Add Employee Leave

        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_LEAVE", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateEmployeeLeaveDtos dto)
        {
            var response = await _service.AddAsync(dto);
            return Ok(response);
        }

        #endregion


        #region GetById Employee Leave

        [HttpGet("{ElCode}/{ElLhHead}/{ElDataperiod}")]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_LEAVE", PermissionOp.View)]
        public async Task<IActionResult> GetById(string ElCode, string ElLhHead, short ElDataperiod)
        {
            var item = await _service.GetByIdAsync(ElCode, ElLhHead, ElDataperiod);
            return item is null ? NotFound() : Ok(item);
        }

        #endregion

        #region DeleteHRMSLoans

        [HttpDelete("{ElCode}/{ElLhHead}/{ElDataperiod}")]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_LEAVE", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(string ElCode, string ElLhHead, short ElDataperiod)
        {
            var result = await _service.DeleteAsync(ElCode, ElLhHead, ElDataperiod);
            return Ok(result);
        }

        #endregion

        #region EditLoans 

        [HttpPost("{ElCode}/{ElLhHead}/{ElDataperiod}")]
        //[RequiresPermission("MANAGE_HRMS_EMPLOYEE_LEAVE", PermissionOp.Edit)]
        public async Task<IActionResult> Update(string ElCode, string ElLhHead, short ElDataperiod, [FromBody] HRMS_UpdateEmployeeLeaveDtos dto)
        {
            var result = await _service.UpdateAsync(ElCode, ElLhHead, ElDataperiod, dto);
            return Ok(result);
        }

        #endregion

    }
}
