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
    [Route("api/hrms/activities/overtime")]
    [Authorize]
    //[HasPermission("MANAGE_HRMS_OVER_TIME")]
    public class OvertimeController : ControllerBase
    {
        private readonly OvertimeService _service;
        public OvertimeController(OvertimeService service)
        {
            _service = service;
        }

        [HttpGet("ReportPdf")]
        public async Task<IActionResult> ReportPdf([FromQuery] int DataPeriod, string pageTitle = "Overtime")
        {
            var data = await _service.GetExportDataAsync(DataPeriod);
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        [HttpGet("ReportExcel")]
        public async Task<IActionResult> ReportExcel([FromQuery] int DataPeriod, string pageTitle = "Overtime")
        {
            var data = await _service.GetExportDataAsync(DataPeriod);
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }


        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.View)]
        public async Task<IActionResult> GetAll([FromQuery] int DataPeriod)
        {
            return Ok(await _service.GetAllAsync(DataPeriod));
        }

        [HttpGet("EmployeeLookup")]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.View)]
        public async Task<IActionResult> EmployeeLookup()
        {
            return Ok(await _service.GetEmployeeLookupAsync());
        }

        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateOvertimeDtos dto)
        {
            return Ok(await _service.AddAsync(dto));
        }
        [HttpGet("NextNumber")]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.Add)]
        public async Task<IActionResult> NextNumber([FromQuery] int DataPeriod)
        {
            return Ok(await _service.GetNextNumberAsync(DataPeriod));
        }

        [HttpGet("{OtNumber:int}")]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.View)]
        public async Task<IActionResult> GetById(int OtNumber, [FromQuery] int DataPeriod)
        {
            var item = await _service.GetByIdAsync(OtNumber, DataPeriod);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpDelete("{OtNumber:int}")]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.Delete)]
        public async Task<IActionResult> DeleteAsync(int OtNumber, [FromQuery] int dataPeriod)
        {
            return Ok(await _service.DeleteAsync(OtNumber, dataPeriod));
        }
        [HttpGet("ApproverLookup")]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.View)]
        public async Task<IActionResult> ApproverLookup()
        {
            return Ok(await _service.GetApproverLookupAsync());
        }

        [HttpPost("{OtNumber:int}")]
        //[RequiresPermission("MANAGE_HRMS_OVER_TIME", PermissionOp.Edit)]
        public async Task<IActionResult> Update(int OtNumber, [FromBody] HRMS_UpdateOvertimeDtos dto)
        {
            return Ok(await _service.UpdateAsync(OtNumber, dto));
        }



        [HttpPost("ImportExcel")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportExcel(
       IFormFile file,
       [FromForm] int financialYearId)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Please select an Excel file." });

            if (!string.Equals(
                Path.GetExtension(file.FileName),
                ".xlsx",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Only .xlsx files are allowed." });
            }

            if (file.Length > 10 * 1024 * 1024)
                return BadRequest(new { message = "File size cannot exceed 10 MB." });

            try
            {
                await using var stream = file.OpenReadStream();

                OvertimeImportResultDto result =
                    await _service.ImportAsync(stream, financialYearId);

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                // Log the exception using your existing application logger.
                return StatusCode(500, new
                {
                    message = "An error occurred while importing overtime records."
                });
            }
        }
    }
}