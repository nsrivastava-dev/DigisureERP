using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;        
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.API.Controllers.Material.Master;
[ApiController]
[Route("api/material/master/item")]
[Authorize]
//[HasPermission("MANAGE_MATERIAL_ITEM")]
public class Material_ItemController : ControllerBase
{
    private readonly Material_ItemService _service;
    public Material_ItemController(Material_ItemService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Item")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes,PdfExporter.ContentType,$"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Item")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes,ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLookup
    /*
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.View)]
    public async Task<IActionResult> GetLookup()
    {
        var result = await _service.GetLookupAsync();
        return Ok(result);
    }
    */
    #endregion


    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    
        [HttpPost]
        //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] Material_CreateItemDto dto)
        {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }            

#endregion
            
            
    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] Material_UpdateItemDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }
    #endregion
            
  
            
    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_ITEM", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }
    #endregion

    


}