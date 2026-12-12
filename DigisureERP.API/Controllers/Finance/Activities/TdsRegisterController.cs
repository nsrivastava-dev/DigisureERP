using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Activities;

// == TDS Register Transaction (Finance / Activities)
[ApiController]
[Route("api/Finance/Activities/TdsRegister")]
//[HasPermission("MANAGE_FINANCE_TDS_REGISTER")]
[Authorize]
public class TdsRegisterController : ControllerBase
{
    private readonly TdsRegisterService _service;
    public TdsRegisterController(TdsRegisterService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_TDS_REGISTER", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "TDS Register")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_TDS_REGISTER", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "TDS Register")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_TDS_REGISTER", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{trDate}/{trSrNo}")]
    //[RequiresPermission("MANAGE_FINANCE_TDS_REGISTER", PermissionOp.View)]
    public async Task<IActionResult> GetById(DateTime trDate, int trSrNo)
    {
        var item = await _service.GetByIdAsync(trDate, trSrNo);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_TDS_REGISTER", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateTdsRegisterDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{trDate}/{trSrNo}")]
    //[RequiresPermission("MANAGE_FINANCE_TDS_REGISTER", PermissionOp.Edit)]
    public async Task<IActionResult> Update(DateTime trDate, int trSrNo, [FromBody] UpdateTdsRegisterDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(trDate, trSrNo, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{trDate}/{trSrNo}")]
    //[RequiresPermission("MANAGE_FINANCE_TDS_REGISTER", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(DateTime trDate, int trSrNo)
    {
        var res = new CommonResponse();
        res = await _service.DeleteAsync(trDate, trSrNo);
        return Ok(res);
    }
    #endregion
}
