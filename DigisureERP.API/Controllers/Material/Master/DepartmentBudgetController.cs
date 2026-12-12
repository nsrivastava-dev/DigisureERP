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
[Route("api/material/master/departmentbudget")]
//[HasPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET")]
[Authorize]
public class DepartmentBudgetController : ControllerBase
{
    private readonly DepartmentBudgetService _service;
    public DepartmentBudgetController(DepartmentBudgetService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "DepartmentBudget")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes,PdfExporter.ContentType,$"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "DepartmentBudget")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes,ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLookup
    /*
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.View)]
    public async Task<IActionResult> GetLookup()
    {
        var result = await _service.GetLookupAsync();
        return Ok(result);
    }
    */
    #endregion


    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{bDataperiod}/{bDepartment}/{bBudgetCode}")]
    //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.View)]
    public async Task<IActionResult> GetById(short bDataperiod, string bDepartment, int bBudgetCode)
    {
        var item = await _service.GetByIdAsync(bDataperiod, bDepartment, bBudgetCode);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    
        [HttpPost]
        //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentBudgetDto dto)
        {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }            

#endregion
            
            
    #region Update
    [HttpPost("{bDataperiod}/{bDepartment}/{bBudgetCode}")]
    //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.Edit)]
    public async Task<IActionResult> Update(short bDataperiod, string bDepartment, int bBudgetCode, [FromBody] UpdateDepartmentBudgetDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(bDataperiod, bDepartment, bBudgetCode, dto);
        return Ok(res);
    }
    #endregion
            
    
            
    #region Delete
    [HttpDelete("{bDataperiod}/{bDepartment}/{bBudgetCode}")]
    //[RequiresPermission("MANAGE_MATERIAL_DEPARTMENT_BUDGET", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short bDataperiod, string bDepartment, int bBudgetCode)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(bDataperiod, bDepartment, bBudgetCode);
        return Ok(res);
    }
    #endregion

    


}