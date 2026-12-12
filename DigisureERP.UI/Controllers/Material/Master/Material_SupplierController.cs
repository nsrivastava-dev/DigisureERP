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
[Route("material/master/Supplier/[action]")]
public class Material_SupplierController : Controller
{
    private readonly MaterialApiClient _api;
    public Material_SupplierController(MaterialApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Supplier";
        //return View();
        return View("~/Views/material/master/Supplier/Index.cshtml");
    }
    #endregion

    #region ReportSupplierPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetSupplierPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"Supplier_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportSupplierExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetSupplierExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"Supplier_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetSupplierLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetSupplierLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetSupplierAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Material_CreateSupplierDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateSupplierAsync(dto);
            return Ok(res);

        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
            

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Update(string id, [FromBody] Material_UpdateSupplierDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateSupplierAsync(id, dto);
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
            var res  = await _api.DeleteSupplierAsync(id);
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
            var res = new Material_SupplierDto();
            res = await _api.GetSupplierByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

}