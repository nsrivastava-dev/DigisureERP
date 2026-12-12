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
[Route("hrms/master/PrintSalaryHeads/[action]")]
public class PrintSalaryHeadsController : Controller
{
    private readonly HrmsApiClient _api;
    public PrintSalaryHeadsController(HrmsApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Print Salary Heads";
        //return View();
        return View("~/Views/hrms/master/PrintSalaryHeads/Index.cshtml");
    }
    #endregion

    #region ReportPrintSalaryHeadsPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetPrintSalaryHeadsPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"PrintSalaryHeads_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportPrintSalaryHeadsExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetPrintSalaryHeadsExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"PrintSalaryHeads_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetPrintSalaryHeadsLookup    
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetPrintSalaryHeadsLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetPrintSalaryHeadsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(byte id)
    {
        try
        {
            var res = new HRMS_PrintSalaryHeadsDto();
            res = await _api.GetByIdPrintSalaryHeadsAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreatePrintSalaryHeadsDto dto)
    {
        try 
        {
            var response = await _api.CreatePrintSalaryHeadsAsync(dto);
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

    public async Task<IActionResult> Update(byte id, [FromBody] HRMS_UpdatePrintSalaryHeadsDto dto)
    {
        try 
        {
            var res = await _api.UpdatePrintSalaryHeadsAsync(id, dto); 
            return Ok(res); 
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
    public async Task<IActionResult> Delete(byte id)
    {
        try 
        {
            var res = await _api.DeletePrintSalaryHeadsAsync(id); 
            return Ok(res); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion


        
}