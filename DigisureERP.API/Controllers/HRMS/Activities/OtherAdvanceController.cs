using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Activities;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Services.HRMS.Activities;
using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.HRMS.Activities
{
    
    [ApiController]
    [Route("api/hrms/activities/otheradvance")]
    [Authorize]
    //[HasPermission("MANAGE_HRMS_OTHER_ADVANCE")]
    public class OtherAdvanceController : ControllerBase
    {
        private readonly OtherAdvanceService _service;
        public OtherAdvanceController(OtherAdvanceService service) => _service = service;


        #region ReportPdf
        [HttpGet("ReportPdf")]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.View)]
        public async Task<IActionResult> ReportPdf(string pageTitle = "OtherAdvance")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = PdfExporter.Export(data, pageTitle);
            return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        }
        #endregion

        #region ReportExcel
        [HttpGet("ReportExcel")]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.View)]
        public async Task<IActionResult> ReportExcel(string pageTitle = "OtherAdvance")
        {
            var data = await _service.GetExportDataAsync();
            var bytes = ExcelExporter.Export(data, pageTitle);
            return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
        #endregion

        #region Get
        [HttpGet]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.View)]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
        #endregion

        #region GetById
        [HttpGet("{OaEmployee}/{OaType}/{OaYear}/{OaHead}/{OaMonth}")]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.View)]
        public async Task<IActionResult> GetById(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
        {
            var item = await _service.GetByIdAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth);
            return item is null ? NotFound() : Ok(item);
        }
        #endregion


        #region Create
        [HttpPost]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] HRMS_CreateOtherAdvanceDtos dto)
        {

            var res = new CommonResponse();
            res = await _service.AddAsync(dto);
            return Ok(res);

        }

        #endregion


        #region Update
        [HttpPost("{OaEmployee}/{OaType}/{OaYear}/{OaHead}/{OaMonth}")]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.Edit)]
        public async Task<IActionResult> Update(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth, [FromBody] HRMS_UpdateOtherAdvanceDtos dto)
        {
            var res = new CommonResponse();
            res = await _service.UpdateAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth, dto);
            return Ok(res);
        }
        #endregion


        #region Delete
        [HttpDelete("{OaEmployee}/{OaType}/{OaYear}/{OaHead}/{OaMonth}")]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.Delete)]
        public async Task<IActionResult> Delete(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth)
        {
            var res = await _service.DeleteAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth);
            return Ok(res);
        }
        #endregion


        #region Edit

        [HttpPost("{OaEmployee}/{OaType}/{OaYear}/{OaHead}/{OaMonth}")]
        //[RequiresPermission("MANAGE_HRMS_OTHER_ADVANCE", PermissionOp.Edit)]
        public async Task<IActionResult> update(string OaEmployee, byte OaType, short OaYear, string OaHead, int OaMonth, [FromBody] HRMS_UpdateOtherAdvanceDtos dto)
        {
            //await _service.UpdateAsync(EaCode, EaSrNo, dto);
            var result = await _service.UpdateAsync(OaEmployee, OaType, OaYear, OaHead, OaMonth, dto);
            return Ok(result);
        }

        #endregion


    }
}
