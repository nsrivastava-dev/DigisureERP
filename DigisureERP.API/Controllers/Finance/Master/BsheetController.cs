using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Services.Finance.Master;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.API.Controllers.Finance.Master;
[ApiController]
[Route("api/finance/master/bsheet")]
//[HasPermission("MANAGE_FINANCE_BALANCE_SHEET")]
[Authorize]
public class BsheetController : ControllerBase
{
    private readonly BsheetService _service;
    public BsheetController(BsheetService service) => _service = service;

    #region ReportPdf
    [HttpGet("ReportPdf")]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.View)]
    public async Task<IActionResult> ReportPdf(string pageTitle = "Bsheet")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = PdfExporter.Export(data, pageTitle);
        return File(bytes, PdfExporter.ContentType, $"{pageTitle}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet("ReportExcel")]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.View)]
    public async Task<IActionResult> ReportExcel(string pageTitle = "Bsheet")
    {
        var data = await _service.GetExportDataAsync();
        var bytes = ExcelExporter.Export(data, pageTitle);
        return File(bytes, ExcelExporter.ContentType, pageTitle + $"_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLookup            
    [HttpGet("GetLookup")]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.View)]
    public async Task<IActionResult> GetLookup()
    {
        var result = await _service.GetLookupAsync();
        return Ok(result);
    }
    #endregion

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Finance_CreateBsheetDto dto)
    {

        var response = await _service.CreateAsync(dto);
        return Ok(response);

    }

    #endregion


    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] Finance_UpdateBsheetDto dto)
    {
        var response = new CommonResponse();
        response = await _service.UpdateAsync(id, dto);
        return Ok(response);
    }
    #endregion



    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_FINANCE_BALANCE_SHEET", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _service.DeleteAsync(id);
        return Ok(response);
    }
    #endregion




}