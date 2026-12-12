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
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.API.Controllers.MATERIAL.Activity;
[ApiController]
[Route("api/MATERIAL/Activity/budget")]
[Authorize]
//[HasPermission("MANAGE_MATERIAL_BUDGET_ENTRY")]
public class BudgetController : ControllerBase
{
    private readonly BudgetService _service;
    public BudgetController(BudgetService service) => _service = service;

    #region ReportPdf
    //[HttpGet("ReportPdf")]
    ////[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.View)]
    //public async Task<IActionResult> ReportPdf(string pageTitle = "Budget")
    //{
    //    var data = await _service.GetExportDataAsync();
    //    var bytes = PdfExporter.Export(data, pageTitle);
    //    return File(bytes,PdfExporter.ContentType,$"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    //}
    #endregion

    #region ReportExcel
    //[HttpGet("ReportExcel")]
    ////[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.View)]
    //public async Task<IActionResult> ReportExcel(string pageTitle = "Budget")
    //{
    //    var data = await _service.GetExportDataAsync();
    //    var bytes = ExcelExporter.Export(data, pageTitle);
    //    return File(bytes,ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    //}
    #endregion

    #region GetLookup            
    //[HttpGet("GetLookup")]
    ////[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.View)]
    //public async Task<IActionResult> GetLookup()
    //{
    //    var result = await _service.GetLookupAsync();
    //    return Ok(result);
    //}
    #endregion

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{bDataperiod}/{bCcentre}/{bHead}/{bSeason}")]
    //[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetById(short bDataperiod, string bCcentre, int bHead, byte bSeason)
    {
        var item = await _service.GetByIdAsync(bDataperiod, bCcentre, bHead, bSeason);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    
        [HttpPost]
        //[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] Material_CreateBudgetDto dto)
        {

        var response = new CommonResponse();
        response = await _service.CreateAsync(dto);
        return Ok(response);
    
        }            

#endregion
            
            
    #region Update
    [HttpPost("{bDataperiod}/{bCcentre}/{bHead}/{bSeason}")]
    //[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.Edit)]
    public async Task<IActionResult> Update(short bDataperiod, string bCcentre, int bHead, byte bSeason, [FromBody] Material_UpdateBudgetDto dto)
    {
        var response = new CommonResponse();
        response = await _service.UpdateAsync(bDataperiod, bCcentre, bHead, bSeason, dto);
        return Ok(response);
    }
    #endregion
            
    
            
    #region Delete
    [HttpDelete("{bDataperiod}/{bCcentre}/{bHead}/{bSeason}")]
    //[RequiresPermission("MANAGE_MATERIAL_BUDGET_ENTRY", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short bDataperiod, string bCcentre, int bHead, byte bSeason)
    {
        var response = new CommonResponse();
        response = await _service.DeleteAsync(bDataperiod, bCcentre, bHead, bSeason);
        return Ok(response);
    }
    #endregion

    


}