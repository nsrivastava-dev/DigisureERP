using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/BankReconciliation/[action]")]
public class BankReconciliationController : Controller
{
    private readonly DigisureERPApiClient _api;
    public BankReconciliationController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Bank Reconciliation";
        return View("~/Views/Finance/Activities/BankReconciliation/Index.cshtml");
    }

    public IActionResult Statement()
    {
        ViewData["Title"] = "Bank Reconciliation Statement";
        var today = DateTime.Today;
        ViewBag.FromDate = new DateTime(today.Year, 4, 1).ToString("yyyy-MM-dd");
        ViewBag.ToDate   = today.ToString("yyyy-MM-dd");
        return View("~/Views/Finance/Activities/BankReconciliation/Statement.cshtml");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetStatement([FromBody] BankRecoStatementDto dto)
    {
        try { return Ok(await _api.BankRecoGetStatementAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AutoProcess([FromBody] BankRecoAutoProcessDto dto)
    {
        try { return Ok(await _api.BankRecoAutoProcessAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetVouchers([FromBody] BankRecoGetVouchersDto dto)
    {
        try { return Ok(await _api.BankRecoGetVouchersAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetBankStatements([FromBody] BankRecoGetBankStatementsDto dto)
    {
        try { return Ok(await _api.BankRecoGetBankStatementsAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ManualTag([FromBody] BankRecoManualTagDto dto)
    {
        try { return Ok(await _api.BankRecoManualTagAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
