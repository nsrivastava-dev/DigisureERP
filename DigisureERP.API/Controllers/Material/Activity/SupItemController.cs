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
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
namespace DigisureERP.API.Controllers.MATERIAL.Activity;
[ApiController]
[Route("api/MATERIAL/Activity/supitem")]
[Authorize]
//[HasPermission("MANAGE_MATERIAL_SUPPLIER_ITEM")]
public class SupItemController : ControllerBase
{
    private readonly SupItemService _service;
    public SupItemController(SupItemService service) => _service = service;

    #region ReportPdf
    //[HttpGet("ReportPdf")]
    ////[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.View)]
    //public async Task<IActionResult> ReportPdf(string pageTitle = "SupItem")
    //{
    //    var data = await _service.GetExportDataAsync();
    //    var bytes = PdfExporter.Export(data, pageTitle);
    //    return File(bytes,PdfExporter.ContentType,$"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    //}
    #endregion

    #region ReportExcel
    //[HttpGet("ReportExcel")]
    ////[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.View)]
    //public async Task<IActionResult> ReportExcel(string pageTitle = "SupItem")
    //{
    //    var data = await _service.GetExportDataAsync();
    //    var bytes = ExcelExporter.Export(data, pageTitle);
    //    return File(bytes,ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    //}
    #endregion

    #region GetLookup            
    //[HttpGet("GetLookup")]
    ////[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.View)]
    //public async Task<IActionResult> GetLookup()
    //{
    //    var result = await _service.GetLookupAsync();
    //    return Ok(result);
    //}
    #endregion

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{siSupp}/{siItem}")]
    //[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.View)]
    public async Task<IActionResult> GetById(string siSupp, string siItem)
    {
        var item = await _service.GetByIdAsync(siSupp, siItem);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    
        [HttpPost]
        //[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] Material_CreateSupItemDto dto)
        {

        var response = new CommonResponse();
        response = await _service.CreateAsync(dto);
        return Ok(response);
    
        }            

#endregion
            
            
    #region Update
    [HttpPost("{siSupp}/{siItem}")]
    //[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string siSupp, string siItem, [FromBody] Material_UpdateSupItemDto dto)
    {
        var response = new CommonResponse();
        response = await _service.UpdateAsync(siSupp, siItem, dto);
        return Ok(response);
    }
    #endregion
               
    #region Delete
    [HttpDelete("{siSupp}/{siItem}")]
    //[RequiresPermission("MANAGE_MATERIAL_SUPPLIER_ITEM", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string siSupp, string siItem)
    {
        var response = new CommonResponse();
        response = await _service.DeleteAsync(siSupp, siItem);
        return Ok(response);
    }
    #endregion

    


}