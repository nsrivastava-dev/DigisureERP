using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Master;

// ── /CostCentreSetup/Index ───────────────────────────────────
[Authorize]
[Module("Finance")]
[Route("Finance/Master/CostCentreSetup/[action]")]
public class CostCentreSetupController : Controller
{
    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Cost Centre Setup";
        ViewData["ActiveForm"] = "All";
        // return View();
        return View("~/Views/Finance/Master/CostCentreSetup/Index.cshtml");

    }
    #endregion
}

[Authorize]
[Module("Finance")]
[Route("Finance/Master/[controller]/[action]")]
public class MainCostHeadController : Controller
{
    private readonly DigisureERPApiClient _api;
    public MainCostHeadController(DigisureERPApiClient api) => _api = api;

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetMainCostHeadPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"MainCostHead_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetMainCostHeadExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"MainCostHead_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetMainCostHeadsAsync() ?? [];
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(string code)
    {
        var data = await _api.GetMainCostHeadByCodeAsync(code);

        if (data == null)
            return NotFound();

        return Ok(data);
    }
    #endregion

    #region Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateMainCostHeadDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateMainCostHeadAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string code, [FromBody] UpdateMainCostHeadDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateMainCostHeadAsync(code, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try
        {
            var res = await _api.DeleteMainCostHeadAsync(code);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

}

[Authorize]
[Module("Finance")]
[Route("Finance/Master/[controller]/[action]")]
public class DetailCostHeadController : Controller
{
    private readonly DigisureERPApiClient _api;
    public DetailCostHeadController(DigisureERPApiClient api) => _api = api;

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetDetailCostHeadPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"DetailCostHead_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetDetailCostHeadExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"DetailCostHead_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()

    {
        var data = await _api.GetDetailCostHeadsAsync() ?? [];
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetDetailCostHeadsLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(string code)
    {
        var data = await _api.GetDetailCostHeadByCodeAsync(code);

        if (data == null)
            return NotFound();

        return Ok(data);
    }
    #endregion

    #region Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateDetailCostHeadDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateDetailCostHeadAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string code, [FromBody] UpdateDetailCostHeadDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateDetailCostHeadAsync(code, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try
        {
            var res = await _api.DeleteDetailCostHeadAsync(code);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

}

// ── AJAX: /Finance/Master/CostCentre/GetAll|Create|Update|Delete ──
[Authorize]
[Module("Finance")]
[Route("Finance/Master/[controller]/[action]")]
public class CostCentreController : Controller
{
    private readonly DigisureERPApiClient _api;
    public CostCentreController(DigisureERPApiClient api) => _api = api;

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetCostCentrePdfAsync();
        return File(bytes, PdfExporter.ContentType, $"CostCentre_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetCostCentreExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"CostCentre_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetCostCentresAsync() ?? [];
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetByCode
    [HttpGet]
    public async Task<IActionResult> GetByCode(string detailHead, short code)
    {
        var data = await _api.GetCostCentreByKeyAsync(detailHead, code);

        if (data == null)
            return NotFound();

        return Ok(data);
    }
    #endregion

    #region Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateCostCentreDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateCostCentreAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string detailHead, short code, [FromBody] UpdateCostCentreDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateCostCentreAsync(detailHead, code, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string detailHead, short code)
    {
        try
        {
            var res = await _api.DeleteCostCentreAsync(detailHead, code);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

}
