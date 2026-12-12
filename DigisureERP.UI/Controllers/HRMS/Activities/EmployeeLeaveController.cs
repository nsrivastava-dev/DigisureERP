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
    [Route("hrms/Activities/EmployeeLeave/[action]")]
    public class EmployeeLeaveController : Controller
    {
        private readonly HrmsApiClient _api;
        public EmployeeLeaveController(HrmsApiClient api)
        {
            _api = api;
        }

        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Employee Leave";
            return View("~/Views/hrms/Activities/EmployeeLeave/Index.cshtml");
        }

        #endregion


        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetEmployeeLeavePdfAsync();
            return File(bytes, PdfExporter.ContentType, $"EmployeeLeave_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetEmployeeLeaveExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"EmployeeLeave_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion


        #region GetAll

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetEmployeeLeaveAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_EmployeeLeaveDtos>(),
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
        public async Task<IActionResult> GetById(string ElCode, string ElLhHead, short ElDataperiod)
        {
            try
            {
                var res = await _api.GetByIdEmployeeLeaveAsync(ElCode, ElLhHead, ElDataperiod);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion

        #region Create Employee Leave
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateEmployeeLeaveDtos dto)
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
                var response = await _api.CreateEmployeeLeaveAsync(dto);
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


        #region Update Employee Leave
        [HttpPost]
        public async Task<IActionResult> Update(string ElCode, string ElLhHead, short ElDataperiod, [FromBody] HRMS_UpdateEmployeeLeaveDtos dto)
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
                var response = await _api.UpdateEmployeeLeaveAsync(ElCode, ElLhHead, ElDataperiod, dto);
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

        #region Delete Employee Leave

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string ElCode, string ElLhHead, short ElDataperiod)
        {
            try
            {
                var response = await _api.DeleteEmployeeLeaveAsync(ElCode, ElLhHead, ElDataperiod);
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
