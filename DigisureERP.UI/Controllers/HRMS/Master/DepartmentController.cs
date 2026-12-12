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
//== CREATE DATE : 27 Jun 2026
//============================================================================
namespace DigisureERP.UI.Controllers.HRMS.Master;
[Authorize]
[Module("HRMS")]
[Route("hrms/master/Department/[action]")]
public class DepartmentController : Controller
{
    private readonly HrmsApiClient _api;
    public DepartmentController(HrmsApiClient api) => _api = api;
    

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Department";
        //return View();
        return View("~/Views/hrms/master/Department/Index.cshtml");
    }
    #endregion

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetDepartmentPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"Department_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetDepartmentExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"Department_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetDepartmentLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetDepartmentAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new HRMS_DepartmentDto();
            res = await _api.GetByIdDepartmentAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion


    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] HRMS_CreateDepartmentDto dto)
    {
        try
        {
            var response = await _api.CreateDepartmentAsync(dto);
            return Ok(response);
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

    public async Task<IActionResult> Update(string id, [FromBody] HRMS_UpdateDepartmentDto dto)
    {
        try 
        { 
           var response = await _api.UpdateDepartmentAsync(id, dto); 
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
           var response = await _api.DeleteDepartmentAsync(id); 
           return Ok(response); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion        
}