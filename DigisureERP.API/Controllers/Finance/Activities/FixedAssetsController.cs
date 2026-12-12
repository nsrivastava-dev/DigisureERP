using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

// == Fixed Assets (Finance / Activities)
[ApiController]
[Route("api/Finance/Activities/FixedAssets")]
//[HasPermission("MANAGE_FINANCE_FIXED_ASSETS")]
[Authorize]
public class FixedAssetsController : ControllerBase
{
    private readonly FixedAssetService _service;
    public FixedAssetsController(FixedAssetService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Fixed Assets")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Fixed Assets")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetLookup
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.View)]
    public async Task<IActionResult> GetLookup() => Ok(await _service.GetLookupAsync());
    #endregion

    #region GetById
    [HttpGet("{faCode}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.View)]
    public async Task<IActionResult> GetById(int faCode)
    {
        var item = await _service.GetByIdAsync(faCode);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{faCode}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int faCode, [FromBody] UpdateFixedAssetDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(faCode, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{faCode}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSETS", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int faCode)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(faCode);
        return Ok(res);
    }
    #endregion
}
