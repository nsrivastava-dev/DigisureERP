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
[Route("api/hrms/master/lheads")]
[Authorize]
//[HasPermission("MANAGE_HRMS_LEAVE_HEADS")]
public class LHeadsController : ControllerBase
{
    private readonly LHeadsService _service;
    public LHeadsController(LHeadsService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "LeaveHeads")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "LeaveHeads")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLookup
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.View)]
    public async Task<IActionResult> GetLookup()
    {
        var result = await _service.GetLookupAsync();
        return Ok(result);
    }
    #endregion

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    
    [HttpPost]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateLHeadsDto dto)
    {
        var response = await _service.CreateAsync(dto);
        return Ok(response);

    }            

#endregion
            
            
    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] HRMS_UpdateLHeadsDto dto)
    {
        var response = new CommonResponse();
        response = await _service.UpdateAsync(id, dto);
        return Ok(response);
    }
    #endregion
            
    
            
    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_HRMS_LEAVE_HEADS", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var response = await _service.DeleteAsync(id);
        return Ok(response);
    }
    #endregion

    


}