using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Reports;

[Authorize]
[Module("Finance")]
[Route("Finance/Reports/CashBook/[action]")]
public class CashBookController : Controller
{
    private readonly FinanceApiClient _api;
    public CashBookController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Cash Book";
        var today = DateTime.Today;
        ViewBag.FromDate = new DateTime(today.Year, 4, 1).ToString("yyyy-MM-dd");
        ViewBag.ToDate   = today.ToString("yyyy-MM-dd");
        return View("~/Views/Finance/Reports/CashBook/Index.cshtml");
    }
    #endregion

    #region GetData
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetData([FromBody] CashBookRequestDto dto)
    {
        try { return Ok(await _api.GetCashBookAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
}
