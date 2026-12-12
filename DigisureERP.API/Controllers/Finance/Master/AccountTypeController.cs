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
[Route("api/Finance/Master/AccountType")]
//[HasPermission("MANAGE_FINANCE_ACCOUNT_TYPE")]
[Authorize]
public class AccountTypeController : ControllerBase
{
    private readonly AccountTypeService _service;
    public AccountTypeController(AccountTypeService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Account Type")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Account Type")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetLookup
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.View)]
    public async Task<IActionResult> GetLookup() => Ok(await _service.GetLookupAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.View)]
    public async Task<IActionResult> GetById(short id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateAccountTypeDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.Edit)]
    public async Task<IActionResult> Update(short id, [FromBody] UpdateAccountTypeDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_ACCOUNT_TYPE", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }
    #endregion
}