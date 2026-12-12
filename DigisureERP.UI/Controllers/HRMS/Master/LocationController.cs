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
//== CREATE DATE : 26 Jun 2026
//============================================================================
namespace DigisureERP.UI.Controllers.HRMS.Master;
[Authorize]
[Module("HRMS")]
[Route("hrms/master/location/[action]")]
public class LocationController : Controller
{
    private readonly HrmsApiClient _api;
    public LocationController(HrmsApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Location";
        //return View();
        return View("~/Views/hrms/master/Location/Index.cshtml");
    }
    #endregion

    #region ReportLocationPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetLocationPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"Location_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportLocationExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetLocationExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"Location_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLocationLookup    
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetLocationLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetLocationAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var res = new HRMS_LocationDto();
            res = await _api.GetByIdLocationAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateLocationDto dto)
    {
        try 
        {
            var response = await _api.CreateLocationAsync(dto);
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

    public async Task<IActionResult> Update(int id, [FromBody] HRMS_UpdateLocationDto dto)
    {
        try 
        { 
           var response = await _api.UpdateLocationAsync(id, dto); 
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
    public async Task<IActionResult> Delete(int id)
    {
        try 
        {
            var response = await _api.DeleteLocationAsync(id); 
            return Ok(response); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion        
}