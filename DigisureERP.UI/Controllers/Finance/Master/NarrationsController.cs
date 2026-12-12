using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;
//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
//using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================UI@Controllers================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Master;
[Authorize]
[Module("Finance")]
[Route("finance/master/Narrations/[action]")]
public class NarrationsController : Controller
{
    private readonly FinanceApiClient _api;
    public NarrationsController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Narrations";
        //return View();
        return View("~/Views/finance/master/Narrations/Index.cshtml");
    }
    #endregion

    #region ReportNarrationsPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetNarrationsPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"Narrations_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportNarrationsExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetNarrationsExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"Narrations_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetNarrationsLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetNarrationsLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetNarrationsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var res = new Finance_NarrationsDto();
            var response = await _api.GetByIdNarrationsAsync(id);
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
    public async Task<IActionResult> Create([FromBody] Finance_CreateNarrationsDto dto)
    {
        try
        {
            var response = await _api.CreateNarrationsAsync(dto);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion


    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Update(int id, [FromBody] Finance_UpdateNarrationsDto dto)
    {
        try
        {
            var response = await _api.UpdateNarrationsAsync(id, dto);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var response = await _api.DeleteNarrationsAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion



}