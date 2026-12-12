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
    [Route("api/hrms/activities/leaveslip")]
    [Authorize]
    //[HasPermission("MANAGE_HRMS_LEAVE_SLIP")]
    public class LeaveSlipController : ControllerBase
    {
        private readonly LeaveSlipService _service;
        public LeaveSlipController(LeaveSlipService service)
        {
            _service = service;
        }


        #region ReportPdf
        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf(string pageTitle = "Leave Slip")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel(string pageTitle = "Leave Slip")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion



        #region GetAll
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_LEAVE_SLIP", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        #endregion

        #region Add Leave Slip

        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_LEAVE_SLIP", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateLeaveSlipDtos dto)
        {
            var response = await _service.AddAsync(dto);
            return Ok(response);
        }

        #endregion


        #region GetByIdLeaveSlip

        [HttpGet("{LsNumber}")]
        //[RequiresPermission("MANAGE_HRMS_LEAVE_SLIP", PermissionOp.View)]
        public async Task<IActionResult> GetById(int LsNumber)
        {
            var item = await _service.GetByIdAsync(LsNumber);
            return item is null ? NotFound() : Ok(item);
        }

        #endregion

        #region DeleteHRMSLeaveSlip

        [HttpDelete("{LsNumber}")]
        //[RequiresPermission("MANAGE_HRMS_LEAVE_SLIP", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(int LsNumber)
        {
            var result = await _service.DeleteAsync(LsNumber);
            return Ok(result);
        }

        #endregion

        #region EditLoans 

        [HttpPost("{LsNumber}")]
        //[RequiresPermission("MANAGE_HRMS_LEAVE_SLIP", PermissionOp.Edit)]
        public async Task<IActionResult> Update(int LsNumber, [FromBody] HRMS_UpdateLeaveSlipDtos dto)
        {
            var result = await _service.UpdateAsync(LsNumber, dto);
            return Ok(result);
        }

        #endregion

    }
}
