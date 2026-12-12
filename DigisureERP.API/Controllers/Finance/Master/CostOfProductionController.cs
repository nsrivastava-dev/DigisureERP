using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;

using DigisureERP.Application.Services.Finance.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Master;

// == Added By Jaya on 09.07.2026
[ApiController]
[Route("api/Finance/Master/CostOfProduction")]
//[HasPermission("MANAGE_FINANCE_COST_OF_PRODUCTION")]
[Authorize]
public class CostOfProductionController : ControllerBase
{
    private readonly CostOfProductionService _service;
    public CostOfProductionController(CostOfProductionService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Cost Of Production")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Cost Of Production")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.View)]
    public async Task<IActionResult> GetLookup() => Ok(await _service.GetLookupAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.View)]
    public async Task<IActionResult> GetById(short id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateCostOfProductionDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.Edit)]
    public async Task<IActionResult> Update(short id, [FromBody] UpdateCostOfProductionDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_COST_OF_PRODUCTION", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }
    #endregion

}
