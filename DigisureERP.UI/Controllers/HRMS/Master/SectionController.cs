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
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.UI.Controllers.HRMS.Master;
[Authorize]
[Module("HRMS")]
[Route("hrms/master/Section/[action]")]
public class SectionController : Controller
{
    private readonly HrmsApiClient _api;
    public SectionController(HrmsApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Section";
        //return View();
        return View("~/Views/hrms/master/Section/Index.cshtml");
    }
    #endregion

    #region ReportSectionPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetSectionPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"Section_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportSectionExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetSectionExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"Section_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetSectionLookup    
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetSectionLookupAsync();
        return Json(data);
    }
    #endregion


    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetSectionAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new HRMS_SectionDto();
            res = await _api.GetByIdSectionAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion


    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateSectionDto dto)
    {
        try 
        {
            var response = await _api.CreateSectionAsync(dto);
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

    public async Task<IActionResult> Update(string id, [FromBody] HRMS_UpdateSectionDto dto)
    {
        try 
        { 
            var response = await _api.UpdateSectionAsync(id, dto); 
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
            var response = await _api.DeleteSectionAsync(id); 
            return Ok(response); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion


        
}