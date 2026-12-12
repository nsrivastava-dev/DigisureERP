using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.XlsIO.Implementation;

namespace DigisureERP.UI.Controllers.HRMS.Activities
{
    [Authorize]
    [Module("HRMS")]
    [Route("hrms/Activities/LeaveSlip/[action]")]
    public class LeaveSlipController : Controller
    {
        private readonly HrmsApiClient _api;
        public LeaveSlipController(HrmsApiClient api)
        {
            _api = api;
        }

        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Leave Slip";
            return View("~/Views/hrms/Activities/LeaveSlip/Index.cshtml");
        }
        #endregion


        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetLeaveSlipPdfAsync();
            return File(bytes, PdfExporter.ContentType, $"LeaveSlip_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetLeaveSlipExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"LeaveSlip_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion


        #region GetAll Leave Slip

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetLeaveSlipAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_LeaveSlipDtos>(),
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
        public async Task<IActionResult> GetById(int LsNumber)
        {
            try
            {
                var res = await _api.GetByIdLeaveSlipAsync(LsNumber);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion

        #region Create Leave Slip
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateLeaveSlipDtos dto)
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
                var response = await _api.CreateLeaveSlipAsync(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Create Loans Error: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);

                return StatusCode(500, new { error = ex.Message });
            }
        }


        #endregion


        #region Update Leave Slip
        [HttpPost]
        public async Task<IActionResult> Update(int LsNumber, [FromBody] HRMS_UpdateLeaveSlipDtos dto)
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
                var response = await _api.UpdateLeaveSlipAsync(LsNumber, dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Create Loans Error: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);
                return BadRequest(new { error = ex.Message });
            }
        }

        #endregion


        #region Delete Leave Slip

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int LsNumber)
        {
            try
            {
                var response = await _api.DeleteLeaveSlipAsync(LsNumber);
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
