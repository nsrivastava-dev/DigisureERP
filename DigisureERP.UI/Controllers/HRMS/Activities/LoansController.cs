using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.HRMS.Activities
{

    [Authorize]
    [Module("HRMS")]
    [Route("hrms/Activities/Loans/[action]")]
    public class LoansController : Controller
    {
        private readonly HrmsApiClient _api;
        public LoansController(HrmsApiClient api)
        {
            _api = api;
        }


        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Loans";
            return View("~/Views/hrms/Activities/Loans/Index.cshtml");
        }

        #endregion

        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetLoansPdfAsync();
            return File(bytes, PdfExporter.ContentType, $"Loans_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion

        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetLoansExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"Loans_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetLoansAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_LoansDtos>(),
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
        public async Task<IActionResult> GetById(int lNumber)
        {
            try
            {
                var res = new HRMS_LoansDtos();
                res = await _api.GetLoansByIdAsync(lNumber);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
        #endregion



        #region CreateLoans
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateLoansDtos? dto)
        {
            try
            {
                if (dto == null){
                    return BadRequest(new
                    {
                        error = "Please Fill Required fields",
                        contentType = Request.ContentType,
                        contentLength = Request.ContentLength
                    });
                }
                var response = await _api.CreateLoansAsync(dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Create Loans Error: " + ex.Message);
                Console.WriteLine("Stack Trace: " + ex.StackTrace);

                return StatusCode(500, new{error = ex.Message});
            }
        }


        #endregion


        #region UpdateLoans
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int lNumber, [FromBody] HRMS_UpdateLoansDtos dto)
        {
            try
            {
                var response = await _api.UpdateLoansAsync(lNumber, dto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        #endregion


        #region Delete

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int lNumber)
        {
            try
            {
                var response = await _api.DeleteLoansAsync(lNumber);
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
