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
    [Route("api/hrms/activities/outduty")]
    [Authorize]
    //[HasPermission("MANAGE_HRMS_OUT_DUTY")]
    public class OutDutyController : ControllerBase
    {
        private readonly OutDutyService _service;
        public OutDutyController(OutDutyService service)
        {
            _service = service;
        }

        #region ReportPdf
        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf(string pageTitle = "Out Duty")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion

        #region ReportExcel
        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel(string pageTitle = "Out Duty")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_OUT_DUTY", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        #endregion

        #region Add Out Duty
        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_OUT_DUTY", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateOutDutyDtos dto)
        {
            var response = await _service.AddAsync(dto);
            return Ok(response);
        }

        #endregion

        #region GetByIdOutDuty
        [HttpGet("{OdNumber}")]
        //[RequiresPermission("MANAGE_HRMS_OUT_DUTY", PermissionOp.View)]
        public async Task<IActionResult> GetById(int OdNumber)
        {
            var item = await _service.GetByIdAsync(OdNumber);
            return item is null ? NotFound() : Ok(item);
        }

        #endregion

        #region DeleteHRMSOutDuty
        [HttpDelete("{OdNumber}")]
        //[RequiresPermission("MANAGE_HRMS_OUT_DUTY", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(int OdNumber)
        {
            var result = await _service.DeleteAsync(OdNumber);
            return Ok(result);
        }

        #endregion

        #region EditOutDuty 
        [HttpPost("{OdNumber}")]
        //[RequiresPermission("MANAGE_HRMS_OUT_DUTY", PermissionOp.Edit)]
        public async Task<IActionResult> Update(int OdNumber, [FromBody] HRMS_UpdateOutDutyDtos dto)
        {
            var result = await _service.UpdateAsync(OdNumber, dto);
            return Ok(result);
        }

        #endregion

    }
}
