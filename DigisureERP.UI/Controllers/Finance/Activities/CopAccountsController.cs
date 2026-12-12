using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/CopAccounts/[action]")]
public class CopAccountsController : Controller
{
    private readonly DigisureERPApiClient _api;
    public CopAccountsController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "COP Accounts";
        return View("~/Views/Finance/Activities/CopAccounts/Index.cshtml");
    }

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetCopAccountsPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"CopAccounts_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetCopAccountsExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"CopAccounts_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

    }
    #endregion

    #region Get All
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetCopAccountsAsync();
        return Json(new { result = data, count = data.Count });
    }

    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(short caCop, string caAcCode)
    {
        try
        {
            var res = new CopAccountDto();
            var response = await _api.GetByIdCopAccountAsync(caCop, caAcCode);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

    #region Create

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateCopAccountDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateCopAccountAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Update 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(short caCop, string caAcCode, [FromBody] UpdateCopAccountDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateCopAccountAsync(caCop, caAcCode, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete

    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short caCop, string caAcCode)
    {
      
        try
        {
            var res = new CommonResponse();
            res = await _api.DeleteCopAccountAsync(caCop, caAcCode);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion
}
