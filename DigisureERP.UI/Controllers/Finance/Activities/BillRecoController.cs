using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers=================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 30 Sep 2026
//== Finance Bill Reconciliation (Tag Debtors / Creditors) MVC Controller
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/BillReco/[action]")]
public class BillRecoController : Controller
{
    private readonly DigisureERPApiClient _api;
    public BillRecoController(DigisureERPApiClient api) => _api = api;

    #region View
    public IActionResult Index(string? accountCode = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        ViewData["Title"] = "Tag Debtors / Creditors (Bill Reconciliation)";
        ViewBag.PreselectedAccount = accountCode ?? "";
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd") ?? new DateTime(DateTime.Now.Year, 4, 1).ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
        return View("~/Views/Finance/Activities/BillReco/Index.cshtml");
    }
    #endregion

    #region GET Proxies
    [HttpGet]
    public async Task<IActionResult> SearchAccounts([FromQuery] string? query)
        => Json(await _api.BillRecoSearchAccountsAsync(query));

    [HttpGet]
    public async Task<IActionResult> GetData(
        [FromQuery] string accountCode,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] bool onlyBalance = true,
        [FromQuery] string? refFilter = null,
        [FromQuery] decimal? amountFilter = null)
        => Json(await _api.BillRecoGetDataAsync(accountCode, fromDate, toDate, onlyBalance, refFilter, amountFilter));
    #endregion

    #region POST Proxies
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tag([FromBody] BillRecoTagRequestDto dto)
        => Json(await _api.BillRecoTagAsync(dto));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TagOpening([FromBody] BillRecoTagOpeningRequestDto dto)
        => Json(await _api.BillRecoTagOpeningAsync(dto));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Untag([FromBody] BillRecoUntagRequestDto dto)
        => Json(await _api.BillRecoUntagAsync(dto));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UntagAll([FromBody] BillRecoUntagAllRequestDto dto)
        => Json(await _api.BillRecoUntagAllAsync(dto));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AutoTagFifo([FromBody] BillRecoAutoTagRequestDto dto)
        => Json(await _api.BillRecoAutoTagFifoAsync(dto));
    #endregion
}
