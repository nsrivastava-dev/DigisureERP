using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Master;

// == Added By Jaya on 09.07.2026
[Authorize]
[Module("Finance")]
[Route("Finance/Master/CostOfProduction/[action]")]
public class CostOfProductionController : Controller
{
    private readonly DigisureERPApiClient _api;
    public CostOfProductionController(DigisureERPApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Cost of Production";
        return View("~/Views/Finance/Master/CostOfProduction/Index.cshtml");
    }
    #endregion

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetCostOfProductionPdfAsync();
        return File(bytes, "application/pdf", $"CostOfProduction_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetCostOfProductionExcelAsync();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"CostOfProduction_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetCostOfProductionsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(short id)
    {
        try
        {
            var res = new CostOfProductionDto();
            var response = await _api.GetByIdCostOfProductionAsync(id);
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
        var data = await _api.GetCostOfProductionsLookupAsync();
        return Json(data);
    }
    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateCostOfProductionDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateCostOfProductionAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(short id, [FromBody] UpdateCostOfProductionDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateCostOfProductionAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short id)
    {
        try
        {
            var res = await _api.DeleteCostOfProductionAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

}
