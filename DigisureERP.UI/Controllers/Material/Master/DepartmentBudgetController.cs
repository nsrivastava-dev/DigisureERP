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
[Route("material/master/DepartmentBudget/[action]")]
public class DepartmentBudgetController : Controller
{
    private readonly MaterialApiClient _api;
    public DepartmentBudgetController(MaterialApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Department Budget";
        //return View();
        return View("~/Views/material/master/DepartmentBudget/Index.cshtml");
    }
    #endregion

    #region ReportDepartmentBudgetPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetDepartmentBudgetPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"DepartmentBudget_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportDepartmentBudgetExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetDepartmentBudgetExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"DepartmentBudget_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetDepartmentBudgetLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetDepartmentBudgetLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetDepartmentBudgetAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentBudgetDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateDepartmentBudgetAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
            

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string compositeKey, [FromBody] UpdateDepartmentBudgetDto dto)
    {
        try 
        {
            var parts = compositeKey.Split("~~");
            var bDataperiod = short.Parse(parts[0]);
            var bDepartment = parts[1];
            var bBudgetCode = int.Parse(parts[2]);
            var res = new CommonResponse();
           res =  await _api.UpdateDepartmentBudgetAsync(bDataperiod, bDepartment, bBudgetCode, dto);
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
            var parts = compositeKey.Split("~~");
            var bDataperiod = short.Parse(parts[0]);
            var bDepartment = parts[1];
            var bBudgetCode = int.Parse(parts[2]);
            var res = new CommonResponse();
           res =  await _api.DeleteDepartmentBudgetAsync(bDataperiod, bDepartment, bBudgetCode);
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
            var bDepartment = parts[1];
            var bBudgetCode = int.Parse(parts[2]);

            var res = await _api.GetDepartmentBudgetByIdAsync(
                bDataperiod,
                bDepartment,
                bBudgetCode);

            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                error = ex.Message
            });
        }
    }

    #endregion


}