using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

// == Fixed Asset Detail (Finance / Activities)
[ApiController]
[Route("api/Finance/Activities/FixedAssetDetail")]
//[HasPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL")]
[Authorize]
public class FixedAssetDetailController : ControllerBase
{
    private readonly FixedAssetDetailService _service;
    public FixedAssetDetailController(FixedAssetDetailService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Fixed Asset Detail")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Fixed Asset Detail")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{fdCode}/{fdDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL", PermissionOp.View)]
    public async Task<IActionResult> GetById(int fdCode, DateTime fdDate)
    {
        var item = await _service.GetByIdAsync(fdCode, fdDate);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetDetailDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{fdCode}/{fdDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int fdCode, DateTime fdDate, [FromBody] UpdateFixedAssetDetailDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(fdCode, fdDate, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{fdCode}/{fdDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_DETAIL", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int fdCode, DateTime fdDate)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(fdCode, fdDate);
        return Ok(res);
    }
    #endregion
}
