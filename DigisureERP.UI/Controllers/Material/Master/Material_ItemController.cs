using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;

//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
//using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Material.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================UI@Controllers================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Material.Master;
[Authorize]
[Module("Material")]
[Route("material/master/Item/[action]")]
public class Material_ItemController : Controller
{
    private readonly MaterialApiClient _api;
    public Material_ItemController(MaterialApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Item";
        //return View();
        return View("~/Views/material/master/Item/Index.cshtml");
    }
    #endregion

    #region ReportItemPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetItemPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"Item_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportItemExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetItemExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"Item_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetItemLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetItemLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetItemAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Material_CreateItemDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateItemAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
            

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Update(string id, [FromBody] Material_UpdateItemDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateItemAsync(id,dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion



    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var res = await _api.DeleteItemAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new Material_ItemDto();
            res = await _api.GetItemByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    #endregion  
}