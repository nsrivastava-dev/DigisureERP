using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static System.Net.WebRequestMethods;

namespace DigisureERP.UI.Controllers.Finance.Activities;

// == Fixed Assets (Finance / Activities)
[Authorize]
[Module("Finance")]
[Route("Finance/Activities/FixedAssets/[action]")]
public class FixedAssetsController : Controller
{
    private readonly DigisureERPApiClient _api;
    public FixedAssetsController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Fixed Assets";
        return View("~/Views/Finance/Activities/FixedAssets/Index.cshtml");
    }

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetFixedAssetsPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"FixedAssets_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetFixedAssetsExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"FixedAssets_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetFixedAssetsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int faCode)
    {
        try
        {
            var res = new FixedAssetDto();
            var response = await _api.GetByIdFixedAssetAsync(faCode);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

    #region GetLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetFixedAssetLookupAsync();
        return Ok(data);
    }
    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateFixedAssetAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int faCode, [FromBody] UpdateFixedAssetDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateFixedAssetAsync(faCode, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int faCode)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.DeleteFixedAssetAsync(faCode);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
}
