using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/BankCheque/[action]")]
public class BankChequeController : Controller
{
    private readonly DigisureERPApiClient _api;
    public BankChequeController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Bank Cheque";
        return View("~/Views/Finance/Activities/BankCheque/Index.cshtml");
    }

    #region ReportPdf

    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetBankChequesPdfAsync();
        return File(bytes, "application/pdf", $"BankCheque_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion


    #region ReportBankChequesExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetBankChequesExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"BankCheque_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

    }
    #endregion

    #region Get All

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetBankChequesAsync();
        return Json(new
        { 
            result = data, 
            count = data.Count 
        });
    }

    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int bcBank, string bcCheque)
    {
        try
        {
            var res = new BankChequeDto();
            var response = await _api.GetByIdBankChequesAsync(bcBank, bcCheque);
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
    public async Task<IActionResult> Create([FromBody] CreateBankChequeDto dto)
    {
        try 
        {
            return Ok(await _api.CreateBankChequeAsync(dto)); 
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
    public async Task<IActionResult> Update(int bcBank, string bcCheque, [FromBody] UpdateBankChequeDto dto)
    {
        try
        { 
            return Ok(await _api.UpdateBankChequeAsync(bcBank, bcCheque, dto)); 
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
    public async Task<IActionResult> Delete(int bcBank, string bcCheque)
    {
        try
        { 
            return Ok(await _api.DeleteBankChequeAsync(bcBank, bcCheque));
        }
        catch (Exception ex) 
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion
}
