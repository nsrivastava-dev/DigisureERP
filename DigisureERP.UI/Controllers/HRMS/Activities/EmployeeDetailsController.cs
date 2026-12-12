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
    [Route("hrms/Activities/EmployeeDetails/[action]")]

    public class EmployeeDetailsController : Controller
    {

        private readonly HrmsApiClient _api;
        public EmployeeDetailsController(HrmsApiClient api)
        {
            _api = api;
        }


        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Employee Details";
            return View("~/Views/hrms/Activities/EmployeeDetails/Index.cshtml");
        }

        #endregion


        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetEmployeeDetailsPdfAsync();
            return File(bytes, PdfExporter.ContentType, $"EmployeeDetails_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion


        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetEmployeeDetailsExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"EmployeeDetails_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion


        #region GetAll

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetEmployeeDetailsAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_EmpDetailsDto>(),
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
        public async Task<IActionResult> GetById(string edCode, string edSlHead)
        {
            try
            {
                var res = new HRMS_EmpDetailsDto();
                res = await _api.GetByIdBankAsync(edCode, edSlHead);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        #endregion


        #region CreateEmployeeDetails
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateEmpDetailsDto dto)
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
                var response = await _api.CreateEmployeeDetailsAsync(dto);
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


        #region UpdateEmployeeDetails
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string edCode, string edSlHead, [FromBody] HRMS_UpdateEmpDetailsDto dto)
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
                var response = await _api.UpdateEmployeeDetailsAsync(edCode, edSlHead, dto);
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


        #region DeleteEmployeeDetils

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string edCode, string edSlHead)
        {
            try
            {
                var response = await _api.DeleteEmployeeDetailsAsync(edCode, edSlHead);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion

        //#region Overtime Entry Excel Format

        //[HttpGet]
        //public IActionResult DownloadOvertimeTemplate()
        //{
        //    byte[] fileBytes =
        //        ExcelTemplateHelper.GenerateOverTimeTemplate();

        //    return File(
        //        fileBytes,
        //        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //        "Overtime_Entry_Template.xlsx"
        //    );
        //}
        //#endregion
    }
}
