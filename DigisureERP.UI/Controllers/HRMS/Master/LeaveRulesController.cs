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
[Route("hrms/master/LeaveRules/[action]")]
public class LeaveRulesController : Controller
{
    private readonly HrmsApiClient _api;
    public LeaveRulesController(HrmsApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Leave Rules";
        //return View();
        return View("~/Views/hrms/master/LeaveRules/Index.cshtml");
    }
    #endregion

    #region ReportLeaveRulesPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetLeaveRulesPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"LeaveRules_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportLeaveRulesExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetLeaveRulesExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"LeaveRules_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLeaveRulesLookup    
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetLeaveRulesLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetLeaveRulesAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(string compositeKey)
    {
        try
        {
            var parts = compositeKey.Split("~~");
            var lrCategory = parts[0];
            var lrLeave = parts[1];
           var res = await _api.GetByIdLeaveRulesAsync(lrCategory, lrLeave);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateLeaveRulesDto dto)
    {
        try 
        {
            var response = await _api.CreateLeaveRulesAsync(dto);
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

    public async Task<IActionResult> Update(string compositeKey, [FromBody] HRMS_UpdateLeaveRulesDto dto)
    {
        try 
        {
            var parts = compositeKey.Split("~~");
            var lrCategory = parts[0];
            var lrLeave = parts[1];
            var response = await _api.UpdateLeaveRulesAsync(lrCategory, lrLeave, dto);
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

    public async Task<IActionResult> Delete(string compositeKey)
    {
        try 
        {
            var parts = compositeKey.Split("~~");
            var lrCategory = parts[0];
            var lrLeave = parts[1];
           var res = await _api.DeleteLeaveRulesAsync(lrCategory, lrLeave);
            return Ok(res);
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message});  
        }
    }
    #endregion


        
}