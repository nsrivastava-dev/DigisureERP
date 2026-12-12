using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Services.Finance.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace DigisureERP.API.Controllers.Finance.Master;

[ApiController]
[Route("api/Finance/Master/MainCostHead")]
//[HasPermission("MANAGE_MAIN_COST_HEAD")]
[Authorize]
public class MainCostHeadController : ControllerBase
{
    private readonly MainCostHeadService _service;
    public MainCostHeadController(MainCostHeadService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_MAIN_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Main Cost Head")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_MAIN_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Main Cost Head")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_MAIN_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{code}")]
    //[RequiresPermission("MANAGE_MAIN_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> GetById(string code)
    {
        var item = await _service.GetByCodeAsync(code);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_MAIN_COST_HEAD", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateMainCostHeadDto dto)
    {
        var res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{code}")]
    //[RequiresPermission("MANAGE_MAIN_COST_HEAD", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string code, [FromBody] UpdateMainCostHeadDto dto)
    {
        var res = await _service.UpdateAsync(code, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{code}")]
    //[RequiresPermission("MANAGE_MAIN_COST_HEAD", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await _service.DeleteAsync(code);
        return Ok(res);
    }
    #endregion
}


[ApiController]
[Route("api/Finance/Master/DetailCostHead")]
//[HasPermission("MANAGE_DETAIL_COST_HEAD")]
[Authorize]
public class DetailCostHeadController : ControllerBase
{
    private readonly DetailCostHeadService _service;
    public DetailCostHeadController(DetailCostHeadService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Detail Cost Head")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Detail Cost Head")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetLookup
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> GetLookup() => Ok(await _service.GetLookupAsync());
    #endregion

    #region GetById
    [HttpGet("{code}")]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.View)]
    public async Task<IActionResult> GetById(string code)
    {
        var item = await _service.GetByCodeAsync(code);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateDetailCostHeadDto dto)
    {
        var res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{code}")]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string code, [FromBody] UpdateDetailCostHeadDto dto)
    {
        var res = await _service.UpdateAsync(code, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{code}")]
    //[RequiresPermission("MANAGE_DETAIL_COST_HEAD", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string code)
    {
        var res = await _service.DeleteAsync(code);
        return Ok(res);
    }
    #endregion
}

[ApiController]
[Route("api/Finance/Master/CostCentre")]
//[HasPermission("MANAGE_COST_CENTRE")]
[Authorize]
public class CostCentreController : ControllerBase
{
    private readonly CostCentreService _service;
    public CostCentreController(CostCentreService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_COST_CENTRE", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Cost Centre")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_COST_CENTRE", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Cost Centre")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_COST_CENTRE", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetByCode
    [HttpGet("{detailHead}/{code}")]
    //[RequiresPermission("MANAGE_COST_CENTRE", PermissionOp.View)]
    public async Task<IActionResult> GetByCode(string detailHead, short code)
    {
        var item = await _service.GetByKeyAsync(detailHead, code);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create
    [HttpPost]
    //[RequiresPermission("MANAGE_COST_CENTRE", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateCostCentreDto dto)
    {
        var res = await _service.CreateAsync(dto);
        return Ok(res);
    }
    #endregion

    #region Update
    [HttpPost("{detailHead}/{code}")]
    //[RequiresPermission("MANAGE_COST_CENTRE", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string detailHead, short code, [FromBody] UpdateCostCentreDto dto)
    {
        var res = await _service.UpdateAsync(detailHead, code, dto);
        return Ok(res);
    }
    #endregion

    #region Delete
    [HttpDelete("{detailHead}/{code}")]
    //[RequiresPermission("MANAGE_COST_CENTRE", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string detailHead, short code)
    {
        var res = await _service.DeleteAsync(detailHead, code);
        return Ok(res);
    }
    #endregion
}