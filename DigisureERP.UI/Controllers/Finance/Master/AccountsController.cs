using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Material.Master;

//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
//using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 09 Jul 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Master;
[Authorize]
[Module("Finance")]
[Route("finance/master/accounts/[action]")]
public class AccountsController : Controller
{
    private readonly FinanceApiClient _api;
    public AccountsController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Accounts";
        //return View();
        return View("~/Views/finance/master/accounts/Index.cshtml");
    }
    #endregion

    #region ReportAccountsPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetAccountsPdfAsync();
        return File(bytes,PdfExporter.ContentType,$"Accounts_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportAccountsExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetAccountsExcelAsync();
        return File(bytes,ExcelExporter.ContentType,$"Accounts_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAccountsLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetAccountsLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAccountGroupLookup
    [HttpGet]
    public async Task<IActionResult> GetAccountGroupLookup()
    {
        var data = await _api.GetAccountGroupLookupAsync();
        return Json(data);
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetAccountsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new Finance_AccountsDto();
            var response = await _api.GetByIdAccountsAsync(id);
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
    public async Task<IActionResult> Create([FromBody] Finance_CreateAccountsDto dto)
    {
        try 
        {
            var response = await _api.CreateAccountsAsync(dto);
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

    public async Task<IActionResult> Update(string id, [FromBody] Finance_UpdateAccountsDto dto)
    {
        try 
        { 
            var response = await _api.UpdateAccountsAsync(id, dto);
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
            var response = await _api.DeleteAccountsAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new{error = ex.Message});
        }
    }
    #endregion

    #region InvalidLedger
    [HttpGet]
    public IActionResult InvalidLedger()
    {
        ViewData["Title"] = "Fix Invalid Ledger Accounts";
        return View("~/Views/finance/master/accounts/InvalidLedger.cshtml");
    }
    #endregion

    #region GetInvalidLedger
    [HttpGet]
    public async Task<IActionResult> GetInvalidLedger()
    {
        var data = await _api.GetInvalidLedgerAccountsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region FixInvalidLedger
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FixInvalidLedger()
    {
        try
        {
            var response = await _api.FixInvalidLedgerAccountsAsync();
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion
}