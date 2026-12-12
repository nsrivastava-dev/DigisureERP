using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Finance.Master;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.HRMS.Activities
{
    [Authorize]
    [Module("HRMS")]
    [Route("hrms/activities/outduty/[action]")]
    public class OutDutyController : Controller
    {
        private readonly HrmsApiClient _api;
        public OutDutyController(HrmsApiClient api) => _api = api;

        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Out Duty";
            return View("~/Views/hrms/Activities/OutDuty/Index.cshtml");
        }

        #endregion

        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetOutDutyPdfAsync();
            return File(bytes, PdfExporter.ContentType, $"OutDuty_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion

        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetOutDutyExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"OutDuty_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetOutDutyAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_OutDutyDtos>(),
                    count = 0
                });
            }

            return Ok(new
            {
                result = data,
                count = data.Count
            });
        }

        #endregion


        #region GetById
        [HttpGet]
        public async Task<IActionResult> GetById(int OdNumber)
        {
            try
            {
                var res = new HRMS_OutDutyDtos();
                res = await _api.GetByIdOutDutyAsync(OdNumber);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        #endregion

        #region Create Out Duty
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateOutDutyDtos dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        error = "Please Fill Required fields",
                        contentType = Request.ContentType,
                        contentLength = Request.ContentLength
                    });
                }
                var response = await _api.CreateOutDutyAsync(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Create Out Duty Error: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);
                return BadRequest(new { error = ex.Message });
            }
        }


        #endregion

        #region Update Out duty
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int OdNumber, [FromBody] HRMS_UpdateOutDutyDtos dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        error = "Please Fill Required fields",
                        contentType = Request.ContentType,
                        contentLength = Request.ContentLength
                    });
                }
                var response = await _api.UpdateOutDutyAsync(OdNumber, dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Create Out Duty Error: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);
                return BadRequest(new { error = ex.Message });
            }
        }

        #endregion

        #region Delete
        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int OdNumber)
        {
            try
            {
                var response = await _api.DeleteOutDutyAsync(OdNumber);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion
    }
}
