using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;        
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Services.MATERIAL.Activity;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
namespace DigisureERP.API.Controllers.MATERIAL.Activity;
[ApiController]
[Route("api/MATERIAL/Activity/quality")]
[Authorize]
//[HasPermission("MANAGE_MATERIAL_QAULITY_DETAIL")]
public class QualityController : ControllerBase
{
    private readonly QualityService _service;
    public QualityController(QualityService service) => _service = service;

    #region ReportPdf
    //[HttpGet("ReportPdf")]
    ////[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.View)]
    //public async Task<IActionResult> ReportPdf(string pageTitle = "Quality")
    //{
    //    var data = await _service.GetExportDataAsync();
    //    var bytes = PdfExporter.Export(data, pageTitle);
    //    return File(bytes,PdfExporter.ContentType,$"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    //}
    #endregion

    #region ReportExcel
    //[HttpGet("ReportExcel")]
    ////[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.View)]
    //public async Task<IActionResult> ReportExcel(string pageTitle = "Quality")
    //{
    //    var data = await _service.GetExportDataAsync();
    //    var bytes = ExcelExporter.Export(data, pageTitle);
    //    return File(bytes,ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    //}
    #endregion

    #region GetLookup            
    //[HttpGet("GetLookup")]
    ////[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.View)]
    //public async Task<IActionResult> GetLookup()
    //{
    //    var result = await _service.GetLookupAsync();
    //    return Ok(result);
    //}
    #endregion

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{qcItem}/{qcParam}")]
    //[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.View)]
    public async Task<IActionResult> GetById(string qcItem, int qcParam)
    {
        var item = await _service.GetByIdAsync(qcItem, qcParam);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    
        [HttpPost]
        //[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] Material_CreateQualityDto dto)
        {

        var response = new CommonResponse();
        response = await _service.CreateAsync(dto);
        return Ok(response);
    
        }            

#endregion
            
            
    #region Update
    [HttpPost("{qcItem}/{qcParam}")]
    //[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string qcItem, int qcParam, [FromBody] Material_UpdateQualityDto dto)
    {
        var response = new CommonResponse();
        response = await _service.UpdateAsync(qcItem, qcParam, dto);
        return Ok(response);
    }
    #endregion
            
    
            
    #region Delete
    [HttpDelete("{qcItem}/{qcParam}")]
    //[RequiresPermission("MANAGE_MATERIAL_QAULITY_DETAIL", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string qcItem, int qcParam)
    {
        var response = new CommonResponse();
        response = await _service.DeleteAsync(qcItem, qcParam);
        return Ok(response);
    }
    #endregion

    


}