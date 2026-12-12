using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

[ApiController]
[Route("api/Finance/Activities/BankStatement")]
//[HasPermission("MANAGE_FINANCE_BANK_STATEMENT")]
[Authorize]
public class BankStatementController : ControllerBase
{
    private readonly BankStatementService _service;
    public BankStatementController(BankStatementService service) => _service = service;

    #region Report Pdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Bank Statement")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    #endregion

    #region Report Excel

    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Bank Statement")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }

    #endregion

    #region GetAll

    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    #endregion

    #region GetById

    [HttpGet("{bsBank}/{bsDate}/{bsSrNo}")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.View)]
    public async Task<IActionResult> GetById(int bsBank, DateTime bsDate, int bsSrNo)
    {
        var item = await _service.GetByIdAsync(bsBank, bsDate, bsSrNo);
        return item is null ? NotFound() : Ok(item);
    }

    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateBankStatementDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update

    [HttpPost("{bsBank}/{bsDate}/{bsSrNo}")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int bsBank, DateTime bsDate, int bsSrNo, [FromBody] UpdateBankStatementDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(bsBank, bsDate, bsSrNo, dto);
        return Ok(res);
    }

    #endregion

    #region Delete

    [HttpDelete("{bsBank}/{bsDate}/{bsSrNo}")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int bsBank, DateTime bsDate, int bsSrNo)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(bsBank, bsDate, bsSrNo);
        return Ok(res);
    }

    #endregion

    #region BulkImport

    [HttpPost("BulkImport")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_STATEMENT", PermissionOp.Add)]
    public async Task<IActionResult> BulkImport([FromBody] BankStatementBulkImportDto dto)
    {
        var res = await _service.BulkImportAsync(dto);
        return Ok(res);
    }

    #endregion
}
