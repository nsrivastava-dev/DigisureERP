using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

// == Fixed Asset Addition (Finance / Activities)
[Authorize]
[Module("Finance")]
[Route("Finance/Activities/FixedAssetAddition/[action]")]
public class FixedAssetAdditionController : Controller
{
    private readonly DigisureERPApiClient _api;
    public FixedAssetAdditionController(DigisureERPApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Fixed Asset Addition";
        return View("~/Views/Finance/Activities/FixedAssetAddition/Index.cshtml");
    }
    #endregion

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetFixedAssetAdditionPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"FixedAssetAddition_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetFixedAssetAdditionExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"FixedAssetAddition_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetFixedAssetAdditionsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int ftCode, DateTime ftDate)
    {
        try
        {
            var res = new FixedAssetAdditionDto();
            var response = await _api.GetByIdFixedAssetAdditionAsync(ftCode, ftDate);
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
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetAdditionDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateFixedAssetAdditionAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int ftCode, DateTime ftDate, [FromBody] UpdateFixedAssetAdditionDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateFixedAssetAdditionAsync(ftCode, ftDate, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int ftCode, DateTime ftDate)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.DeleteFixedAssetAdditionAsync(ftCode, ftDate);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
}
