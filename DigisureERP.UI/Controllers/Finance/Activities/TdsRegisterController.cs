using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

// == TDS Register Transaction (Finance / Activities)
[Authorize]
[Module("Finance")]
[Route("Finance/Activities/TdsRegister/[action]")]
public class TdsRegisterController : Controller
{
    private readonly DigisureERPApiClient _api;
    public TdsRegisterController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "TDS Register";
        return View("~/Views/Finance/Activities/TdsRegister/Index.cshtml");
    }

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetTdsRegisterPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"TdsRegister_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetTdsRegisterExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"TdsRegister_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetTdsRegistersAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(DateTime trDate, int trSrNo)
    {
        try
        {
            var res = new TdsRegisterDto();
            var response = await _api.GetByIdTdsRegisterAsync(trDate, trSrNo);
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
    public async Task<IActionResult> Create([FromBody] CreateTdsRegisterDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateTdsRegisterAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(DateTime trDate, int trSrNo, [FromBody] UpdateTdsRegisterDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateTdsRegisterAsync(trDate, trSrNo, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(DateTime trDate, int trSrNo)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.DeleteTdsRegisterAsync(trDate, trSrNo);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
}
