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
[Route("hrms/master/Shift/[action]")]
public class ShiftController : Controller
{
    private readonly HrmsApiClient _api;
    public ShiftController(HrmsApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Shift";
        //return View();
        return View("~/Views/hrms/master/Shift/Index.cshtml");
    }
    #endregion

    #region ReportShiftPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetShiftPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"Shift_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportShiftExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetShiftExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"Shift_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetShiftLookup    
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetShiftLookupAsync();
        return Json(data);
    }
    #endregion


    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetShiftAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new HRMS_ShiftDto();
            res = await _api.GetByIdShiftAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateShiftDto dto)
    {
        try 
        {
            var response = await _api.CreateShiftAsync(dto);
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

    public async Task<IActionResult> Update(string id, [FromBody] HRMS_UpdateShiftDto dto)
    {
        try 
        { 
            var response = await _api.UpdateShiftAsync(id, dto); 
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
            var response = await _api.DeleteShiftAsync(id); 
            return Ok(response); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion


        
}