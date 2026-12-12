using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.Services.HRMS.Master;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.API.Controllers.HRMS.Master;
[ApiController]
[Route("api/hrms/master/leaverules")]
[Authorize]
//[HasPermission("MANAGE_HRMS_LEAVE_RULES")]
public class LeaveRulesController : ControllerBase
{
    private readonly LeaveRulesService _service;
    public LeaveRulesController(LeaveRulesService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    public async Task<IActionResult> ReportPdf(string pageTitle = "LeaveRules")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    public async Task<IActionResult> ReportExcel(string pageTitle = "LeaveRules")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLookup
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_RULES", PermissionOp.View)]
    public async Task<IActionResult> GetLookup()
    {
        var result = await _service.GetLookupAsync();
        return Ok(result);
    }
    #endregion

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_RULES", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{lrCategory}/{lrLeave}")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_RULES", PermissionOp.View)]
    public async Task<IActionResult> GetById(string lrCategory, string lrLeave)
    {
        var item = await _service.GetByIdAsync(lrCategory, lrLeave);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    
   [HttpPost]
   //[RequiresPermission("MANAGE_HRMS_LEAVE_RULES", PermissionOp.Add)]
   public async Task<IActionResult> Create([FromBody] HRMS_CreateLeaveRulesDto dto)
    {
        var response = await _service.CreateAsync(dto);
        return Ok(response);

    }            

#endregion
            
            
    #region Update
    [HttpPost("{lrCategory}/{lrLeave}")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_RULES", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string lrCategory, string lrLeave, [FromBody] HRMS_UpdateLeaveRulesDto dto)
    {
        var response = new CommonResponse();
        response = await _service.UpdateAsync(lrCategory, lrLeave, dto);
        return Ok(response);
    }
    #endregion
            
    
            
    #region Delete
    [HttpDelete("{lrCategory}/{lrLeave}")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_RULES", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string lrCategory, string lrLeave)
    {
        var response = await _service.DeleteAsync(lrCategory, lrLeave);
        return Ok(response);
    }
    #endregion

    


}