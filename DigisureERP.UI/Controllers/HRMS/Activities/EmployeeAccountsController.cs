using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.HRMS.Activities
{
    [Authorize]
    [Module("HRMS")]
    [Route("hrms/Activities/EmployeeAccounts/[action]")]
    public class EmployeeAccountsController : Controller
    {
        private readonly HrmsApiClient _api;
        public EmployeeAccountsController(HrmsApiClient api)
        {
            _api = api;
        }



        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Employee Accounts";
            return View("~/Views/hrms/Activities/EmployeeAccounts/Index.cshtml");
        }

        #endregion


        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetEmployeeAccountsPdfAsync();
            return File(bytes, PdfExporter.ContentType, $"EmployeeAccounts_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetEmployeeAccountsExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"EmployeeAccounts_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetEmployeeAccountsAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_EmployeeAccountsDtos>(),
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
        public async Task<IActionResult> GetById(string eaCode, byte eaSrNo)
        {
            try
            {
                var res = new HRMS_EmployeeAccountsDtos();
                res = await _api.GetByIdBankAsync(eaCode, eaSrNo);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        #endregion

        #region CreateEmployeeAccounts
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] CreateHRMS_EmployeeAccountsDtos dto)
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
                var response = await _api.CreateEmployeeAccountsAsync(dto);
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



        #region UpdateEmployeeAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string eaCode, byte eaSrNo, [FromBody] UpdateHRMS_EmployeeAccountsDtos dto)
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
                var response = await _api.UpdateEmployeeAccountsAsync(eaCode, eaSrNo, dto);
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


        #region Delete

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string eaCode, byte eaSrNo)
        {
            try
            {
                var response = await _api.DeleteEmployeeAccountsAsync(eaCode, eaSrNo);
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
