using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Services.Finance.Activities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 28 Sep 2026
//== Finance Voucher Entry API (Cash, Bank, Journal)
//============================================================================
namespace DigisureERP.API.Controllers.Finance.Activities;

[ApiController]
[Route("api/Finance/Activities/VoucherEntry")]
//[HasPermission("MANAGE_FINANCE_VOUCHER_ENTRY")]
[Authorize]
public class VoucherEntryController : ControllerBase
{
    private readonly VoucherEntryService _service;
    public VoucherEntryController(VoucherEntryService service) => _service = service;

    #region Lookups
    [HttpGet("VoucherTypes")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetVoucherTypes([FromQuery] int? nature)
        => Ok(await _service.GetVoucherTypesAsync(nature));

    [HttpGet("TransactionTypes")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetTransactionTypes([FromQuery] string? voucherType)
        => Ok(await _service.GetTransactionTypesAsync(voucherType));

    [HttpGet("BankAccounts")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetBankAccounts()
        => Ok(await _service.GetBankAccountsAsync());

    [HttpGet("CashAccounts")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetCashAccounts()
        => Ok(await _service.GetCashAccountsAsync());

    [HttpGet("SearchAccounts")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> SearchAccounts(
      [FromQuery] string? query = null,
      [FromQuery] int maxResults = 30,
      [FromQuery] bool salesPartyOnly = false)
    {
        query = query?.Trim() ?? string.Empty;

        if (!salesPartyOnly && query.Length < 2)
        {
            return Ok(new List<VoucherEntryAccountLookupDto>());
        }

        return Ok(await _service.SearchAccountsAsync(
            query,
            maxResults,
            salesPartyOnly));
    }

    [HttpGet("CostCentres")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetCostCentres()
        => Ok(await _service.GetCostCentresAsync());

    [HttpGet("PartyChequeName")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetPartyChequeName([FromQuery] string accountCode)
        => Ok(new { chequeName = await _service.GetPartyChequeNameAsync(accountCode) });

    [HttpGet("PartyTdsInfo")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetPartyTdsInfo([FromQuery] string accountCode)
        => Ok(await _service.GetPartyTdsInfoAsync(accountCode));

    [HttpGet("OutstandingBills")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetOutstandingBills(
        [FromQuery] string accountCode,
        [FromQuery] string? voucherType = null,
        [FromQuery] int? voucherNumber = null)
        => Ok(await _service.GetOutstandingBillsAsync(accountCode, voucherType, voucherNumber));

    [HttpGet("AccountBalance")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetAccountBalance([FromQuery] string accountCode)
        => Ok(await _service.GetAccountBalanceAsync(accountCode));

    [HttpGet("NextVoucherNumber")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetNextVoucherNumber([FromQuery] string voucherType, [FromQuery] DateTime date)
        => Ok(await _service.GetNextVoucherNumberAsync(voucherType, date));

    [HttpGet("ControlSettings")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetControlSettings()
        => Ok(await _service.GetControlSettingsAsync());
    #endregion

    #region Voucher Details (for view/edit)
    [HttpGet("{voucherType}/{voucherNumber}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.View)]
    public async Task<IActionResult> GetVoucher(string voucherType, int voucherNumber, [FromQuery] short? dataPeriod = null)
    {
        var result = await _service.GetVoucherAsync(voucherType, voucherNumber, dataPeriod);
        return result is null ? NotFound() : Ok(result);
    }
    #endregion

    #region Validate
    [HttpPost("Validate")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.Add)]
    public async Task<IActionResult> Validate([FromBody] VoucherEntrySubmissionDto dto)
        => Ok(await _service.ValidateAsync(dto));
    #endregion

    #region Save
    [HttpPost("Save")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.Add)]
    public async Task<IActionResult> Save([FromBody] VoucherEntrySubmissionDto dto)
    {
        var result = await _service.SaveAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }
    #endregion

    #region Generate Sales Payment Receipt
    //[HttpPost("GenerateSalesReceipt/{voucherType}/{voucherNumber}/{dataPeriod}")]
    ////[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.Add)]
    //public async Task<IActionResult> GenerateSalesReceipt(
    //    string voucherType, int voucherNumber, short dataPeriod,
    //    [FromBody] SalePaymentReceiptCreateDto dto)
    //    => Ok(await _service.GenerateSalesReceiptAsync(dataPeriod, voucherType, voucherNumber, dto));


    [HttpPost("GenerateSalesReceipt/{voucherType}/{voucherNumber}/{dataPeriod}")]
    //[RequiresPermission("MANAGE_FINANCE_VOUCHER_ENTRY", PermissionOp.Add)]
    public async Task<IActionResult> GenerateSalesReceipt(
        string voucherType,
        int voucherNumber,
        short dataPeriod,
        [FromBody] SalePaymentReceiptCreateDto dto)
    {
        var result = await _service.GenerateSalesReceiptAsync(
            dataPeriod, voucherType, voucherNumber, dto);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    #endregion



}
