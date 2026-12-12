using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

// == Fixed Asset Sale (Finance / Activities)
[ApiController]
[Route("api/Finance/Activities/FixedAssetSale")]
//[HasPermission("MANAGE_FINANCE_FIXED_ASSET_SALE")]
[Authorize]
public class FixedAssetSaleController : ControllerBase
{
    private readonly FixedAssetSaleService _service;
    public FixedAssetSaleController(FixedAssetSaleService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_SALE", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Fixed Asset Sale")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_SALE", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Fixed Asset Sale")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_SALE", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{fsCode}/{fsDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_SALE", PermissionOp.View)]
    public async Task<IActionResult> GetById(int fsCode, DateTime fsDate)
    {
        var item = await _service.GetByIdAsync(fsCode, fsDate);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_SALE", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetSaleDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{fsCode}/{fsDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_SALE", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int fsCode, DateTime fsDate, [FromBody] UpdateFixedAssetSaleDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(fsCode, fsDate, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{fsCode}/{fsDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_SALE", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int fsCode, DateTime fsDate)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(fsCode, fsDate);
        return Ok(res);
    }
    #endregion
}
