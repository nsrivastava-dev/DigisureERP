using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

// == Fixed Asset Detail (Finance / Activities)
[Authorize]
[Module("Finance")]
[Route("Finance/Activities/FixedAssetDetail/[action]")]
public class FixedAssetDetailController : Controller
{
    private readonly DigisureERPApiClient _api;
    public FixedAssetDetailController(DigisureERPApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Fixed Asset Detail";
        return View("~/Views/Finance/Activities/FixedAssetDetail/Index.cshtml");
    }
    #endregion

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetFixedAssetDetailPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"FixedAssetDetail_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetFixedAssetDetailExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"FixedAssetDetail_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetFixedAssetDetailsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int fdCode, DateTime fdDate)
    {
        try
        {
            var res = new FixedAssetDetailDto();
            var response = await _api.GetByIdFixedAssetDetailAsync(fdCode, fdDate);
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
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetDetailDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateFixedAssetDetailAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int fdCode, DateTime fdDate, [FromBody] UpdateFixedAssetDetailDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateFixedAssetDetailAsync(fdCode, fdDate, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int fdCode, DateTime fdDate)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.DeleteFixedAssetDetailAsync(fdCode, fdDate);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
}