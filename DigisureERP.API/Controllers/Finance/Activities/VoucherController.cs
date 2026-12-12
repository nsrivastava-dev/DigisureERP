using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

// == Voucher Transaction (Finance / Activities)
[ApiController]
[Route("api/Finance/Activities/Voucher")]
//[HasPermission("MANAGE_FINANCE_VOUCHER")]
[Authorize]
public class VoucherController : ControllerBase
{
    private readonly VoucherService _service;
    public VoucherController(VoucherService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Voucher")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Voucher")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{dataPeriod}/{type}/{number}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> GetById(short dataPeriod, string type, int number)
    {
        var item = await _service.GetByIdAsync(dataPeriod, type, number);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateVoucherDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{dataPeriod}/{type}/{number}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.Edit)]
    public async Task<IActionResult> Update(short dataPeriod, string type, int number, [FromBody] UpdateVoucherDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(dataPeriod, type, number, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{dataPeriod}/{type}/{number}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short dataPeriod, string type, int number)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(dataPeriod, type, number);
        return Ok(res);
    }
    #endregion
}

// == Voucher Detail Transaction (Finance / Activities)
[ApiController]
[Route("api/Finance/Activities/VoucherDetail")]
//[HasPermission("MANAGE_FINANCE_VOUCHER")]
[Authorize]
public class VoucherDetailController : ControllerBase
{
    private readonly VoucherDetailService _service;
    public VoucherDetailController(VoucherDetailService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Voucher Detail")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Voucher Detail")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{dataPeriod}/{type}/{number}/{srNo}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.View)]
    public async Task<IActionResult> GetById(short dataPeriod, string type, int number, int srNo)
    {
        var item = await _service.GetByIdAsync(dataPeriod, type, number, srNo);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateVoucherDetailDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{dataPeriod}/{type}/{number}/{srNo}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.Edit)]
    public async Task<IActionResult> Update(short dataPeriod, string type, int number, int srNo, [FromBody] UpdateVoucherDetailDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(dataPeriod, type, number, srNo, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{dataPeriod}/{type}/{number}/{srNo}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short dataPeriod, string type, int number, int srNo)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(dataPeriod, type, number, srNo);
        return Ok(res);
    }
    #endregion
}
