using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.HRMS.Activities
{
    [Authorize]
    [Module("HRMS")]
    [Route("hrms/Activities/LoanRecovery/[action]")]
    public class LoanRecoveryController : Controller
    {
        private readonly HrmsApiClient _api;
        public LoanRecoveryController(HrmsApiClient api)
        {
            _api = api;
        }

        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Loan Recovery";
            return View("~/Views/hrms/Activities/LoanRecovery/Index.cshtml");
        }

        #endregion


        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetLoanRecoveryPdfAsync();
            return File(bytes, PdfExporter.ContentType, $"LoanRecover_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetLoanRecoveryExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"LoanRecovery_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion


        #region GetAll

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetLoanRecoveryAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_LoanRecoveryDtos>(),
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
        public async Task<IActionResult> GetById(int LrNumber, byte LrInstall)
        {
            try
            {
                var res = await _api.GetByIdLoanRecoveryAsync(LrNumber, LrInstall);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion

        #region Create Loan Recovery
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateLoanRecoveryDtos dto)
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
                var response = await _api.CreateLoanRecoveryAsync(dto);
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


        #region Update Loan Recovery
        [HttpPost]
        public async Task<IActionResult> Update(int LrNumber, byte LrInstall, [FromBody] HRMS_UpdateLoanRecoveryDtos dto)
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
                var response = await _api.UpdateLoanRecoveryAsync(LrNumber, LrInstall, dto);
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


        #region Delete Loan Recovery

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int LrNumber, byte LrInstall)
        {
            try
            {
                var response = await _api.DeleteLoanRecoveryAsync(LrNumber, LrInstall);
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
