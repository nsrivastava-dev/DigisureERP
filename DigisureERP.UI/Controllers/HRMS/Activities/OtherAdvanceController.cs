using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Entities.HRMS.Master;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.HRMS.Activities
{
    [Authorize]
    [Module("HRMS")]
    [Route("hrms/Activities/OtherAdvance/[action]")]
    public class OtherAdvanceController : Controller
    {
        private readonly HrmsApiClient _api;
        public OtherAdvanceController(HrmsApiClient api)
        {
            _api = api;
        }

        #region Index
        public IActionResult Index()
        {
            ViewData["Title"] = "Other Advance";
            return View("~/Views/hrms/Activities/OtherAdvance/Index.cshtml");
        }
        #endregion

        #region ReportPdf
        [HttpGet]
        public async Task<IActionResult> ReportPdf()
        {
            var bytes = await _api.GetOtherAdvancePdfAsync();
            return File(bytes, PdfExporter.ContentType, $"OtherAdvance_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion

        #region ReportExcel
        [HttpGet]
        public async Task<IActionResult> ReportExcel()
        {
            var bytes = await _api.GetOtherAdvanceExcelAsync();
            return File(bytes, ExcelExporter.ContentType, $"OtherAdvance_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region GetAll
        [HttpGet]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetAll()
        {
            var data = await _api.GetOtherAdvanceAsync();
            if (data == null)
            {
                return Ok(new
                {
                    result = new List<HRMS_OtherAdvanceDtos>(),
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
        public async Task<IActionResult> GetById(string compositeKey)
        {
            try
            {
                var parts = compositeKey.Split("~~");

                var OaEmployee = parts[0];
                var OaType = byte.Parse(parts[1]);
                var OaYear = short.Parse(parts[2]);
                var OaHead = parts[3];
                var OaMonth = int.Parse(parts[4]);

                var res = await _api.GetByIdOtherAdvanceAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth);

                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
        }

        #endregion

        #region Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateOtherAdvanceDtos dto)
        {
            try
            {
                var res = new CommonResponse();
                res = await _api.CreateOtherAdvanceAsync(dto);
                return Ok(res);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
        #endregion

        #region Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(string compositeKey, [FromBody] HRMS_UpdateOtherAdvanceDtos dto)
        {
            try
            {
                var parts = compositeKey.Split("~~");
                var OaEmployee = parts[0];
                var OaType = byte.Parse(parts[1]);
                var OaYear = short.Parse(parts[2]);
                var OaHead = parts[3];
                var OaMonth = int.Parse(parts[4]);
                var res = new CommonResponse();
                res = await _api.UpdateOtherAdvanceAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth,  dto);
                return Ok(res);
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
        public async Task<IActionResult> Delete(string compositeKey)
        {
            try
            {
                var parts = compositeKey.Split("~~");
                var OaEmployee = parts[0];
                var OaType = byte.Parse(parts[1]);
                var OaYear = short.Parse(parts[2]);
                var OaHead = parts[3];
                var OaMonth = int.Parse(parts[4]);         
                var res = await _api.DeleteOtherAdvaanceAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        #endregion

    }
}
