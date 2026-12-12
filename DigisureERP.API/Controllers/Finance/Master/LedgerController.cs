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
[Route("api/Finance/Master/Ledger")]
//[HasPermission("MANAGE_FINANCE_LEDGER")]
[Authorize]
public class LedgerController : ControllerBase
{
    private readonly LedgerService _service;
    public LedgerController(LedgerService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Ledger")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Ledger")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetLookup
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.View)]
    public async Task<IActionResult> GetLookup() => Ok(await _service.GetLookupAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateLedgerDto dto)
    {
        var res = new CommonResponse();
         res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateLedgerDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }
    #endregion

    #region AccountsLookup
    // Backs the "GL A/c" dropdown on the Ledger form.
    [HttpGet("AccountsLookup")]
    //[RequiresPermission("MANAGE_FINANCE_LEDGER", PermissionOp.View)]
    public async Task<IActionResult> AccountsLookup() => Ok(await _service.GetAccountsLookupAsync());
    #endregion

}
