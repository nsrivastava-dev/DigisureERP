using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.HRMS.Activities
{
    [Authorize]
    [Module("HRMS")]
    [Route("hrms/activities/overtime/[action]")]
    public class OvertimeController : Controller
    {
        private readonly HrmsApiClient _api;
        public OvertimeController(HrmsApiClient api) => _api = api;

        private int FinancialYearID => HttpContext.Session.GetInt32("FinancialYearID") ?? 0;

        public IActionResult Index()
        {
            ViewData["Title"] = "Over Time Entry";
            ViewBag.FinancialYearID = FinancialYearID;
            return View("~/Views/hrms/Activities/Overtime/Index.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetOvertimePdfAsync(FinancialYearID);
            return File(bytes, PdfExporter.ContentType, $"Overtime_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }

        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetOvertimeExcelAsync(FinancialYearID);
            return File(bytes, ExcelExporter.ContentType, $"Overtime_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _api.GetOvertimeAsync(FinancialYearID);
                return Json(new { result = data, count = data.Count });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeLookup()
        {
            return Ok(await _api.GetOvertimeEmployeeLookupAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetApproverLookup()
        {
            return Ok(await _api.GetOvertimeApproverLookupAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetNextNumber()
        {
            try
            {
                var next = await _api.GetOvertimeNextNumberAsync(FinancialYearID);
                return Json(new { nextNumber = next });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int OtNumber)
        {
            try
            {
                var item = await _api.GetByIdOvertimeAsync(OtNumber, FinancialYearID);
                return item is null
                    ? NotFound(new { error = "Over Time not found." })
                    : Json(item);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateOvertimeDtos dto)
        {
            try
            {
                if (dto == null) return BadRequest(new { error = "Please Fill Required fields" });
                dto.DataPeriod = FinancialYearID;
                return Ok(await _api.CreateOvertimeAsync(dto));
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int OtNumber, [FromBody] HRMS_UpdateOvertimeDtos dto)
        {
            try
            {
                if (dto == null) return BadRequest(new { error = "Please Fill Required fields" });
                dto.DataPeriod = FinancialYearID;
                return Ok(await _api.UpdateOvertimeAsync(OtNumber, dto));
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int OtNumber)
        {
            try
            {
                return Ok(await _api.DeleteOvertimeAsync(OtNumber, FinancialYearID));
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpGet]
        public IActionResult DownloadOvertimeTemplate()
        {
            byte[] fileBytes = ExcelTemplateHelper.GenerateOverTimeTemplate();
            return File(fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Overtime_Entry_Template.xlsx");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportOvertimeExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Please select an Excel file." });

            if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Only .xlsx files are allowed." });

            if (FinancialYearID <= 0)
                return BadRequest(new { message = "Financial Year not found in session." });

            try
            {
                await using var stream = file.OpenReadStream();
                var result = await _api.ImportOvertimeExcelAsync(stream, file.FileName, FinancialYearID);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}