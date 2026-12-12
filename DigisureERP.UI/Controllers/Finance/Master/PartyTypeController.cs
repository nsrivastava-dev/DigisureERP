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
[Route("finance/master/PartyType/[action]")]
public class PartyTypeController : Controller
{
    private readonly FinanceApiClient _api;
    public PartyTypeController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Party Type";
        //return View();
        return View("~/Views/finance/master/PartyType/Index.cshtml");
    }
    #endregion

    #region ReportPartyTypePdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetPartyTypePdfAsync();
        return File(bytes, PdfExporter.ContentType, $"PartyType_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportPartyTypeExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetPartyTypeExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"PartyType_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetPartyTypeLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetPartyTypeLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetPartyTypeAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new Finance_PartyTypeDto();
            var response = await _api.GetByIdPartyTypeAsync(id);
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
    public async Task<IActionResult> Create([FromBody] Finance_CreatePartyTypeDto dto)
    {
        try
        {
            var response = await _api.CreatePartyTypeAsync(dto);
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

    public async Task<IActionResult> Update(string id, [FromBody] Finance_UpdatePartyTypeDto dto)
    {
        try
        {
            var response = await _api.UpdatePartyTypeAsync(id, dto);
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

    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var response = await _api.DeletePartyTypeAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion



}