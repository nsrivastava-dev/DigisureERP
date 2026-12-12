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
    [Route("api/hrms/activities/loans")]
    //[HasPermission("MANAGE_HRMS_LOANS")]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly LoansService _service;
        public LoansController(LoansService service)
        {
            _service = service;
        }


        #region ReportPdf
        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf(string pageTitle = "Loans")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion

        #region ReportExcel
        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel(string pageTitle = "Loans")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_LOANS", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        #endregion

        #region Add Loans

        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_LOANS", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateLoansDtos dto)
        {
            var response = await _service.CreateAsync(dto);
            return Ok(response);
        }

        #endregion


        #region GetByIdLoans

        [HttpGet("{LNumber}")]
        //[RequiresPermission("MANAGE_HRMS_LOANS", PermissionOp.View)]
        public async Task<IActionResult> GetById(int LNumber)
        {
            var item = await _service.GetByIdAsync(LNumber);
            return item is null ? NotFound() : Ok(item);
        }

        #endregion

        #region DeleteHRMSLoans

        [HttpDelete("{lNumber}")]
        //[RequiresPermission("MANAGE_HRMS_LOANS", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(int lNumber)
        {
            var result = await _service.DeleteAsync(lNumber);
            return Ok(result);
        }

        #endregion

        #region EditLoans 

        [HttpPost("{lNumber}")]
        //[RequiresPermission("MANAGE_HRMS_LOANS", PermissionOp.Edit)]
        public async Task<IActionResult> Update(int lNumber, [FromBody] HRMS_UpdateLoansDtos dto)
        {
            var result = await _service.UpdateAsync(lNumber, dto);
            return Ok(result);
        }

        #endregion

    }
}
