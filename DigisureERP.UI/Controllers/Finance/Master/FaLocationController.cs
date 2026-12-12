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
[Route("finance/master/FaLocation/[action]")]
public class FaLocationController : Controller
{
    private readonly FinanceApiClient _api;
    public FaLocationController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Location";
        //return View();
        return View("~/Views/finance/master/FaLocation/Index.cshtml");
    }
    #endregion

    #region ReportFaLocationPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetFaLocationPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"FaLocation_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportFaLocationExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetFaLocationExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"FaLocation_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetFaLocationLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetFaLocationLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetFaLocationAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion



    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(byte id)
    {
        try
        {
            var res = new Finance_FaLocationDto();
            var response = await _api.GetByIdFaLoactionAsync(id);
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
    public async Task<IActionResult> Create([FromBody] Finance_CreateFaLocationDto dto)
    {
        try
        {
            var response = await _api.CreateFaLocationAsync(dto);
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

    public async Task<IActionResult> Update(byte id, [FromBody] Finance_UpdateFaLocationDto dto)
    {
        try
        {
            var response = await _api.UpdateFaLocationAsync(id, dto);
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

    public async Task<IActionResult> Delete(byte id)
    {
        try
        {
            var response = await _api.DeleteFaLocationAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion



}