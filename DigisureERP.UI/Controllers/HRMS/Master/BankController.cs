using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.HRMS.Master;
using DigisureERP.Application.DTOs.Material.Master;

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
[Route("hrms/master/Bank/[action]")]
public class BankController : Controller
{
    private readonly HrmsApiClient _api;
    public BankController(HrmsApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Bank";
        //return View();
        return View("~/Views/hrms/master/Bank/Index.cshtml");
    }
    #endregion


    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetBankPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"Bank_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetBankExcelAsync();
        return File(bytes, ExcelExporter.ContentType,$"Bank_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLookup    
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetBankLookupAsync();
        return Json(data);
    }    
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetBankAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(short id)
    {
        try
        {
            var res = new HRMS_BankDto();
            res = await _api.GetByIdBankAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateBankDto dto)
    {
        try 
        {
            var response = await _api.CreateBankAsync(dto);      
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
    public async Task<IActionResult> Update(short id, [FromBody] HRMS_UpdateBankDto dto)
    {
        try 
        { 
           var response = await _api.UpdateBankAsync(id, dto); 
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
    public async Task<IActionResult> Delete(short id)
    {
        try
        {
            var response = await _api.DeleteBankAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion
        
}