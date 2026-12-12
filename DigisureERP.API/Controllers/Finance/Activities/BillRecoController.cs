using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Application.Interfaces.Finance.Activities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 30 Sep 2026
//== Finance Bill Reconciliation (Tag Debtors / Creditors) API
//============================================================================
namespace DigisureERP.API.Controllers.Finance.Activities;

[ApiController]
[Route("api/Finance/Activities/BillReco")]
//[HasPermission("MANAGE_FINANCE_BILL_RECO")]
[Authorize]
public class BillRecoController : ControllerBase
{
    private readonly IBillRecoRepository _repo;
    private readonly ILogger<BillRecoController> _logger;

    public BillRecoController(IBillRecoRepository repo, ILogger<BillRecoController> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    [HttpGet("SearchAccounts")]
    //[RequiresPermission("MANAGE_FINANCE_BILL_RECO", PermissionOp.View)]
    public async Task<IActionResult> SearchAccounts([FromQuery] string? query)
    {
        try
        {
            var accounts = await _repo.SearchAccountsAsync(query);
            return Ok(new { success = true, data = accounts });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching accounts");
            return Ok(new { success = false, message = ex.Message });
        }
    }

    [HttpGet("GetData")]
    //[RequiresPermission("MANAGE_FINANCE_BILL_RECO", PermissionOp.View)]
    public async Task<IActionResult> GetData(
        [FromQuery] string accountCode,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] bool onlyBalance = true,
        [FromQuery] string? refFilter = null,
        [FromQuery] decimal? amountFilter = null)
    {
        var effectiveFrom = fromDate ?? new DateTime(DateTime.Now.Year, 4, 1);
        var effectiveTo = toDate ?? DateTime.Now;
        var result = await _repo.GetTaggingDataAsync(accountCode, effectiveFrom, effectiveTo, onlyBalance, refFilter, amountFilter);
        return Ok(result);
    }

    [HttpPost("Tag")]
    //[RequiresPermission("MANAGE_FINANCE_BILL_RECO", PermissionOp.Add)]
    public async Task<IActionResult> Tag([FromBody] BillRecoTagRequestDto request)
    {
        var result = await _repo.TagVouchersAsync(request);
        return Ok(result);
    }

    [HttpPost("TagOpening")]
    //[RequiresPermission("MANAGE_FINANCE_BILL_RECO", PermissionOp.Add)]
    public async Task<IActionResult> TagOpening([FromBody] BillRecoTagOpeningRequestDto request)
    {
        var result = await _repo.TagOpeningAsync(request);
        return Ok(result);
    }

    [HttpPost("Untag")]
    //[RequiresPermission("MANAGE_FINANCE_BILL_RECO", PermissionOp.Edit)]
    public async Task<IActionResult> Untag([FromBody] BillRecoUntagRequestDto request)
    {
        var result = await _repo.UntagVoucherAsync(request);
        return Ok(result);
    }

    [HttpPost("UntagAll")]
    //[RequiresPermission("MANAGE_FINANCE_BILL_RECO", PermissionOp.Edit)]
    public async Task<IActionResult> UntagAll([FromBody] BillRecoUntagAllRequestDto request)
    {
        var result = await _repo.UntagAllPartyAsync(request.AccountCode);
        return Ok(result);
    }

    [HttpPost("AutoTagFifo")]
    //[RequiresPermission("MANAGE_FINANCE_BILL_RECO", PermissionOp.Add)]
    public async Task<IActionResult> AutoTagFifo([FromBody] BillRecoAutoTagRequestDto request)
    {
        var result = await _repo.AutoTagFifoAsync(request.AccountCode, request.FromDate, request.ToDate);
        return Ok(result);
    }
}
