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
[Route("api/Finance/Activities/CopAccounts")]
//[HasPermission("MANAGE_FINANCE_COP_ACCOUNTS")]
[Authorize]
public class CopAccountsController : ControllerBase
{
    private readonly CopAccountService _service;
    public CopAccountsController(CopAccountService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_COP_ACCOUNTS", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "COP Accounts")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_COP_ACCOUNTS", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "COP Accounts")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region Get All

    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_COP_ACCOUNTS", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    #endregion

    #region Get By ID

    [HttpGet("{caCop}/{caAcCode}")]
    //[RequiresPermission("MANAGE_FINANCE_COP_ACCOUNTS", PermissionOp.View)]
    public async Task<IActionResult> GetById(short caCop, string caAcCode)
    {
        var item = await _service.GetByIdAsync(caCop, caAcCode);
        return item is null ? NotFound() : Ok(item);
    }

    #endregion

    #region Create 
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_COP_ACCOUNTS", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateCopAccountDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }

#endregion

    #region Update 

    [HttpPost("{caCop}/{caAcCode}")]
    //[RequiresPermission("MANAGE_FINANCE_COP_ACCOUNTS", PermissionOp.Edit)]
    public async Task<IActionResult> Update(short caCop, string caAcCode, [FromBody] UpdateCopAccountDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(caCop, caAcCode, dto);
        return Ok(res);
    }

    #endregion

    #region Delete

    [HttpDelete("{caCop}/{caAcCode}")]
    //[RequiresPermission("MANAGE_FINANCE_COP_ACCOUNTS", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short caCop, string caAcCode)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(caCop, caAcCode);
        return Ok(res);
    }
    #endregion
}
