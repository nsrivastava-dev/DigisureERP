using System.Text.RegularExpressions;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers=================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//== Finance Voucher Entry MVC Controller (Cash, Bank, Journal)
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/VoucherEntry/[action]")]
public class VoucherEntryController : Controller
{
    private readonly DigisureERPApiClient _api;
    public VoucherEntryController(DigisureERPApiClient api) => _api = api;

    #region Views
    public IActionResult Cash()
    {
        ViewData["Title"] = "Cash Voucher Entry";
        return View("~/Views/Finance/Activities/VoucherEntry/Cash.cshtml");
    }

    public IActionResult Bank()
    {
        ViewData["Title"] = "Bank Voucher Entry";
        return View("~/Views/Finance/Activities/VoucherEntry/Bank.cshtml");
    }

    public IActionResult Journal()
    {
        ViewData["Title"] = "Journal Voucher Entry";
        return View("~/Views/Finance/Activities/VoucherEntry/Journal.cshtml");
    }
    #endregion

    #region Lookup Proxies (called by JavaScript fetch)
    [HttpGet]
    public async Task<IActionResult> GetVoucherTypes([FromQuery] int? nature)
        => Json(await _api.GetVoucherEntryTypesAsync(nature));

    [HttpGet]
    public async Task<IActionResult> GetTransactionTypes([FromQuery] string? voucherType)
        => Json(await _api.GetVoucherEntryTransactionTypesAsync(voucherType));

    [HttpGet]
    public async Task<IActionResult> GetBankAccounts()
        => Json(await _api.GetVoucherEntryBankAccountsAsync());

    [HttpGet]
    public async Task<IActionResult> GetCashAccounts()
        => Json(await _api.GetVoucherEntryCashAccountsAsync());



    [HttpGet]
    public async Task<IActionResult> SearchAccounts(
    [FromQuery] string? query = null,
    [FromQuery] int maxResults = 30,
    [FromQuery] bool salesPartyOnly = false)
    {
        query ??= string.Empty;

        return Json(await _api.SearchVoucherEntryAccountsAsync(
            query,
            maxResults,
            salesPartyOnly));
    }


    [HttpGet]
    public async Task<IActionResult> GetCostCentres()
        => Json(await _api.GetVoucherEntryCostCentresAsync());

    [HttpGet]
    public async Task<IActionResult> GetControlSettings()
        => Json(await _api.GetVoucherEntryControlSettingsAsync());

    [HttpGet]
    public async Task<IActionResult> GetNextVoucherNumber([FromQuery] string voucherType, [FromQuery] DateTime date)
        => Json(await _api.GetVoucherEntryNextNumberAsync(voucherType, date));

    [HttpGet]
    public async Task<IActionResult> GetAccountBalance([FromQuery] string accountCode)
        => Json(await _api.GetVoucherEntryAccountBalanceAsync(accountCode));

    [HttpGet]
    public async Task<IActionResult> GetPartyChequeName([FromQuery] string accountCode)
        => Json(new { chequeName = await _api.GetVoucherEntryPartyChequeNameAsync(accountCode) });

    [HttpGet]
    public async Task<IActionResult> GetPartyTdsInfo([FromQuery] string accountCode)
        => Json(await _api.GetVoucherEntryPartyTdsInfoAsync(accountCode));

    [HttpGet]
    public async Task<IActionResult> GetOutstandingBills(
        [FromQuery] string accountCode,
        [FromQuery] string? voucherType = null,
        [FromQuery] int? voucherNumber = null)
        => Json(await _api.GetVoucherEntryOutstandingBillsAsync(accountCode, voucherType, voucherNumber));

    [HttpGet]
    public async Task<IActionResult> GetVoucherDetails([FromQuery] string voucherType, [FromQuery] int voucherNumber, [FromQuery] short? dataPeriod = null)
    {
        var result = await _api.GetVoucherEntryDisplayAsync(voucherType, voucherNumber, dataPeriod);
        return result is null ? NotFound() : Json(result);
    }
    #endregion

    #region Validate & Save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Validate([FromBody] VoucherEntrySubmissionDto dto)
    {
        try { return Ok(await _api.ValidateVoucherEntryAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] VoucherEntrySubmissionDto dto)
    {
        try {
            var dataPeriod = dto.IsEdit
                ? dto.DataPeriod                                   // edit
                : HttpContext.Session.GetInt32("FinancialYearID"); // insert 
          //  var finicailyear = HttpContext.Session.GetInt32("FinancialYearID");
            var param = new VoucherEntrySubmissionDto
            {
                Nature = dto.Nature,
                TransactionType = dto.TransactionType,
                VoucherType = dto.VoucherType,
                VoucherNumber = dto.VoucherNumber,
                VoucherDate = dto.VoucherDate,
                DataPeriod = dataPeriod,
                MasterNarration = dto.MasterNarration,
                CashBankCode = dto.CashBankCode,
                BankCode = dto.BankCode,
                ChequeNo = dto.ChequeNo,
                ChequeDate = dto.ChequeDate,
                ChequeName = dto.ChequeName,
                UserInitials = dto.UserInitials,
                IsEdit = dto.IsEdit,
                SalesReceipt = dto.SalesReceipt,
                LineItems = dto.LineItems,

            };
            var res = await _api.SaveVoucherEntryAsync(param);
            return Ok(res);
        
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateSalesReceipt(
    [FromQuery] string voucherType,
    [FromQuery] int voucherNumber,
    [FromQuery] short dataPeriod,
    [FromBody] SalePaymentReceiptCreateDto dto)
    {
        try { return Ok(await _api.GenerateVoucherEntrySalesReceiptAsync(voucherType, voucherNumber, dataPeriod, dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
