using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;
//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
//using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================UI@Controllers================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Master;
[Authorize]
[Module("Finance")]
[Route("finance/master/TransactionType/[action]")]
public class TransactionTypeController : Controller
{
    private readonly FinanceApiClient _api;
    public TransactionTypeController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Transaction Type";
        //return View();
        return View("~/Views/finance/master/TransactionType/Index.cshtml");
    }
    #endregion

    #region ReportTransactionTypePdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetTransactionTypePdfAsync();
        return File(bytes, PdfExporter.ContentType, $"TransactionType_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportTransactionTypeExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetTransactionTypeExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"TransactionType_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetTransactionTypeLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetTransactionTypeLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetTransactionTypeAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var res = new Finance_TransactionTypeDto();
            var response = await _api.GetByIdTranctionTypeAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion


    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Finance_CreateTransactionTypeDto dto)
    {
        try
        {
            var response = await _api.CreateTransactionTypeAsync(dto);
            return response.Success ? Ok(response) : BadRequest(response);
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

    public async Task<IActionResult> Update(int id, [FromBody] Finance_UpdateTransactionTypeDto dto)
    {
        try
        {
            var response = await _api.UpdateTransactionTypeAsync(id, dto);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion



    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var response = await _api.DeleteTransactionTypeAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion



}