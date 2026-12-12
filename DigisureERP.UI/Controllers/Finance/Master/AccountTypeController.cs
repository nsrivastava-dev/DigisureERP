using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Master;

// == Added By Jaya on 09.07.2026
[Authorize]
[Module("Finance")]
[Route("Finance/Master/AccountType/[action]")]
public class AccountTypeController : Controller
{
    private readonly DigisureERPApiClient _api;
    public AccountTypeController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Account Type";
        return View("~/Views/Finance/Master/AccountType/Index.cshtml");
    }

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetAccountTypePdfAsync();
        return File(bytes, "application/pdf", $"AccountType_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetAccountTypeExcelAsync();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"AccountType_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetAccountTypesAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(short id)
    {
        try
        {
            var res = new AccountTypeDto();
            var response = await _api.GetByIdAccountTypeAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

    #region GetLookup
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetAccountTypesLookupAsync();
        return Json(data);
    }
    #endregion

    #region Create 

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateAccountTypeDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateAccountTypeAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(short id, [FromBody] UpdateAccountTypeDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateAccountTypeAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Delete

    [HttpDelete]
    public async Task<IActionResult> Delete(short id)
    {
        try
        {
            var res = await _api.DeleteAccountTypeAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion
}
