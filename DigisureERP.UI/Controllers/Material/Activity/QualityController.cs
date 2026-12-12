using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;

//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
//using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Material.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================UI@Controllers================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 11 Aug 2026
//============================================================================
namespace DigisureERP.UI.Controllers.MATERIAL.Activity;
[Authorize]
[Module("Material")]
[Route("MATERIAL/Activity/Quality/[action]")]
public class QualityController : Controller
{
    private readonly MaterialApiClient _api;
    public QualityController(MaterialApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Qaulity Detail";
        //return View();
        return View("~/Views/MATERIAL/Activity/Quality/Index.cshtml");
    }
    #endregion

    #region ReportQualityPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetQualityPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"Quality_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportQualityExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetQualityExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"Quality_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetQualityLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetQualityLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetQualityAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Material_CreateQualityDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            res = await _api.CreateQualityAsync(dto);
            return Ok(res);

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

    public async Task<IActionResult> Update(string compositeKey, [FromBody] Material_UpdateQualityDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            var parts = compositeKey.Split("~~");
            var qcItem = parts[0];
            var qcParam = int.Parse(parts[1]);
            res = await _api.UpdateQualityAsync(qcItem, qcParam, dto);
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
            var qcItem = parts[0];
            var qcParam = int.Parse(parts[1]);
            res = await _api.DeleteQualityAsync(qcItem, qcParam);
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

            var qcItem = parts[0];
            var qcParam = int.Parse(parts[1]);

            var res = await _api.GetQualityByIdAsync(qcItem, qcParam);

            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion




}