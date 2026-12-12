using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

// == Fixed Asset Sale (Finance / Activities)
[Authorize]
[Module("Finance")]
[Route("Finance/Activities/FixedAssetSale/[action]")]
public class FixedAssetSaleController : Controller
{
    private readonly DigisureERPApiClient _api;
    public FixedAssetSaleController(DigisureERPApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Fixed Asset Sale";
        return View("~/Views/Finance/Activities/FixedAssetSale/Index.cshtml");
    }
    #endregion

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetFixedAssetSalePdfAsync();
        return File(bytes, PdfExporter.ContentType, $"FixedAssetSale_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetFixedAssetSaleExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"FixedAssetSale_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetFixedAssetSalesAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int fsCode, DateTime fsDate)
    {
        try
        {
            var res = new FixedAssetSaleDto();
            var response = await _api.GetByIdFixedAssetSaleAsync(fsCode, fsDate);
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
    public async Task<IActionResult> Create([FromBody] CreateFixedAssetSaleDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateFixedAssetSaleAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int fsCode, DateTime fsDate, [FromBody] UpdateFixedAssetSaleDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateFixedAssetSaleAsync(fsCode, fsDate, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int fsCode, DateTime fsDate)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.DeleteFixedAssetSaleAsync(fsCode, fsDate);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
}
