using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Master;
//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
//using DigisureERP.UI.Services;
using DigisureERP.UI.Services.HRMS.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================UI@Controllers================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Controllers.HRMS.Master;
[Authorize]
[Module("HRMS")]
[Route("hrms/master/SHeads/[action]")]
public class SHeadsController : Controller
{
    private readonly HrmsApiClient _api;
    public SHeadsController(HrmsApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Salary Heads";
        //return View();
        return View("~/Views/hrms/master/SHeads/Index.cshtml");
    }
    #endregion

    #region ReportSHeadsPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetSHeadsPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"SHeads_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportSHeadsExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetSHeadsExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"SHeads_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetSHeadsLookup    
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetSHeadsLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetSHeadsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new HRMS_SHeadsDto();
            res = await _api.GetByIdSHeadsAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateSHeadsDto dto)
    {
        try 
        {
            var response = await _api.CreateSHeadsAsync(dto);
            return Ok(response);
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion
            

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Update(string id, [FromBody] HRMS_UpdateSHeadsDto dto)
    {
        try 
        {
            var response = await _api.UpdateSHeadsAsync(id, dto); 
            return Ok(response); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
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
            var response = await _api.DeleteSHeadsAsync(id); 
            return Ok(response); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion


        
}