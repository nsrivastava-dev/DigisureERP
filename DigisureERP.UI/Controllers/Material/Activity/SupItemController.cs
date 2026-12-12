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
using static System.Net.WebRequestMethods;
//==============================UI@Controllers================================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 10 Aug 2026
//============================================================================
namespace DigisureERP.UI.Controllers.MATERIAL.Activity;
[Authorize]
[Module("Material")]
[Route("MATERIAL/Activity/SupItem/[action]")]
public class SupItemController : Controller
{
    private readonly MaterialApiClient _api;
    public SupItemController(MaterialApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Supplier Item";
        //return View();
        return View("~/Views/MATERIAL/Activity/SupItem/Index.cshtml");
    }
    #endregion

    #region ReportSupItemPdf
    //[HttpGet]
    //public async Task<IActionResult> ReportPdf()
    //{
    //    var bytes = await _api.GetSupItemPdfAsync();
    //    return File(bytes,PdfExporter.ContentType,$"SupItem_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    //}
    #endregion

    #region ReportSupItemExcel
    //[HttpGet]
    //public async Task<IActionResult> ReportExcel()
    //{
    //    var bytes = await _api.GetSupItemExcelAsync();
    //    return File(bytes,ExcelExporter.ContentType,$"SupItem_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    //}
    #endregion

    #region GetSupItemLookup
    //[HttpGet]
    //public async Task<IActionResult> GetLookup()
    //{
    //    var data = await _api.GetSupItemLookupAsync();
    //    return Json(data);
    //}
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetSupItemAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            


    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Material_CreateSupItemDto dto)
    {
        try 
        {
            var res = new CommonResponse();
           res =  await _api.CreateSupItemAsync(dto);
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

    public async Task<IActionResult> Update(string compositeKey, [FromBody] Material_UpdateSupItemDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            var parts = compositeKey.Split("~~");
            var siSupp = parts[0];
            var siItem = parts[1];

           res =  await _api.UpdateSupItemAsync(siSupp, siItem, dto);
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
            var siSupp = parts[0];
            var siItem = parts[1];
           res =  await _api.DeleteSupItemAsync(siSupp, siItem);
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

            var siSupp = parts[0];
            var siItem = parts[1];

            var res = await _api.GetSupItemByIdAsync(siSupp, siItem);

            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion


}