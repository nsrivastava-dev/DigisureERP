using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

// == Fixed Asset Addition (Finance / Activities)
[ApiController]
[Route("api/Finance/Activities/FixedAssetAddition")]
//[HasPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION")]
[Authorize]
public class FixedAssetAdditionController : ControllerBase
{
    private readonly FixedAssetAdditionService _service;
    public FixedAssetAdditionController(FixedAssetAdditionService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Fixed Asset Addition")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Fixed Asset Addition")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{ftCode}/{ftDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION", PermissionOp.View)]
    public async Task<IActionResult> GetById(int ftCode, DateTime ftDate)
    {
        var item = await _service.GetByIdAsync(ftCode, ftDate);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetAdditionDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{ftCode}/{ftDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int ftCode, DateTime ftDate, [FromBody] UpdateFixedAssetAdditionDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(ftCode, ftDate, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{ftCode}/{ftDate}")]
    //[RequiresPermission("MANAGE_FINANCE_FIXED_ASSET_ADDITION", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int ftCode, DateTime ftDate)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(ftCode, ftDate);
        return Ok(res);
    }
    #endregion
}
