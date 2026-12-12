using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;

//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Material.Master;

//using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================UI@Controllers================================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.UI.Controllers.MATERIAL.Activity;
[Authorize]
[Module("Material")]
[Route("MATERIAL/Activity/Budget/[action]")]
public class BudgetController : Controller
{
    private readonly MaterialApiClient _api;
    public BudgetController(MaterialApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "budget Entry";
        //return View();
        return View("~/Views/MATERIAL/Activity/Budget/Index.cshtml");
    }
    #endregion

    #region ReportBudgetPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetBudgetPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"Budget_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportBudgetExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetBudgetExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"Budget_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetBudgetLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetBudgetLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetBudgetAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Material_CreateBudgetDto dto)
    {

        try
        {
            var res = new CommonResponse();
            res = await _api.CreateBudgetAsync(dto);
            return Ok(res);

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

    public async Task<IActionResult> Update(string compositeKey, [FromBody] Material_UpdateBudgetDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            var parts = compositeKey.Split("~~");
            var bDataperiod = short.Parse(parts[0]);
            var bCcentre = parts[1];
            var bHead = int.Parse(parts[2]);
            var bSeason = int.Parse(parts[3]);
            res = await _api.UpdateBudgetAsync(bDataperiod, bCcentre, bHead, bSeason, dto);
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

    public async Task<IActionResult> Delete(string compositeKey)
    {
        try 
        {
            var res = new CommonResponse();
            var parts = compositeKey.Split("~~");
            var bDataperiod = short.Parse(parts[0]);
            var bCcentre = parts[1];
            var bHead = int.Parse(parts[2]);
            var bSeason = int.Parse(parts[3]);
            res =  await _api.DeleteBudgetAsync(bDataperiod, bCcentre, bHead, bSeason);
            return Ok(res);
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message});  
        }
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(string compositeKey)
    {
        try
        {
            var parts = compositeKey.Split("~~");

            var bDataperiod = short.Parse(parts[0]);
            var bCcentre = parts[1];
            var bHead = int.Parse(parts[2]);
            var bSeason = int.Parse(parts[3]);

            var res = await _api.GetBudgetByIdAsync( bDataperiod, bCcentre, bHead, bSeason);

            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

}