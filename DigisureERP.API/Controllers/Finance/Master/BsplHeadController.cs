using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Services.Finance.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace DigisureERP.API.Controllers.Finance.Master;
// == Added By Jaya on 08.07.2026 BSPL Heads
[ApiController]
[Route("api/Finance/Master/BsplHeads")]
//[HasPermission("MANAGE_FINANCE_BSPL_HEADS")]
[Authorize]
public class BsplHeadController : ControllerBase
{
    private readonly BsplHeadService _service;
    public BsplHeadController(BsplHeadService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "BSPL Heads")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "BSPL Heads")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetLookup
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.View)]
    public async Task<IActionResult> GetLookup() => Ok(await _service.GetLookupAsync());
    #endregion

    #region GetById
    [HttpGet("{code}")]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.View)]
    public async Task<IActionResult> GetById(decimal code)
    {
        var item = await _service.GetByCodeAsync(code);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateBsplHeadDto dto)
    {
        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{code}")]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.Edit)]
    public async Task<IActionResult> Update(decimal code, [FromBody] UpdateBsplHeadDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(code, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{code}")]
    //[RequiresPermission("MANAGE_FINANCE_BSPL_HEADS", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(decimal code)
    {
        var res = await _service.DeleteAsync(code);
        return Ok(res);
    }
    #endregion
}