using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

[ApiController]
[Route("api/Finance/Activities/BankCheque")]
//[HasPermission("MANAGE_FINANCE_BANK_CHEQUE")]
[Authorize]
public class BankChequeController : ControllerBase
{
    private readonly BankChequeService _service;
    public BankChequeController(BankChequeService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_CHEQUE", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Bank Cheque")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_CHEQUE", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Bank Cheque")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_BANK_CHEQUE", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    #endregion

    #region GetById

    [HttpGet("{bcBank}/{bcCheque}")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_CHEQUE", PermissionOp.View)]
    public async Task<IActionResult> GetById(int bcBank, string bcCheque)
    {
        var item = await _service.GetByIdAsync(bcBank, bcCheque);
        return item is null ? NotFound() : Ok(item);
    }

    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_BANK_CHEQUE", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateBankChequeDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }

    #endregion

    #region Update

    [HttpPost("{bcBank}/{bcCheque}")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_CHEQUE", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int bcBank, string bcCheque, [FromBody] UpdateBankChequeDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(bcBank, bcCheque, dto);
        return Ok(res);
    }

    #endregion

    #region Delete

    [HttpDelete("{bcBank}/{bcCheque}")]
    //[RequiresPermission("MANAGE_FINANCE_BANK_CHEQUE", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int bcBank, string bcCheque)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(bcBank, bcCheque);
        return Ok(res);
    }

    #endregion
}
