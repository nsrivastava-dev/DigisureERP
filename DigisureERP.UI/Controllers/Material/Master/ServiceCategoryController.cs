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
[Route("material/master/ServiceCategory/[action]")]
public class ServiceCategoryController : Controller
{
    private readonly MaterialApiClient _api;
    public ServiceCategoryController(MaterialApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Service Category";
        //return View();
        return View("~/Views/material/master/ServiceCategory/Index.cshtml");
    }
    #endregion

    #region ReportServiceCategoryPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetServiceCategoryPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"ServiceCategory_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportServiceCategoryExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetServiceCategoryExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"ServiceCategory_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetServiceCategoryLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetServiceCategoryLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetServiceCategoryAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateServiceCategoryDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateServiceCategoryAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
            

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Update(short id, [FromBody] UpdateServiceCategoryDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateServiceCategoryAsync(id,dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion



    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Delete(short id)
    {
        try
        {
            var res  = await _api.DeleteServiceCategoryAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion



    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(short id)
    {
        try
        {
            var res = new ServiceCategoryDto();
            res = await _api.GetServiceCategoryByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion  
}