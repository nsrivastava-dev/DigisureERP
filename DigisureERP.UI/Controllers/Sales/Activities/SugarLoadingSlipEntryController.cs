using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.UI.Services.Print_Helpers;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 16 Oct 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Sales.Activities;

[Authorize]
[Module("Sales")]
[Route("sales/activities/sugar-loading-slip/[action]")]
public class SugarLoadingSlipEntryController : Controller
{
    private readonly SalesApiClient _api;
    private readonly ViewRenderService _view;
    public SugarLoadingSlipEntryController(SalesApiClient api, ViewRenderService view)
    {
        _api = api;
        _view = view;
    }

    #region Index

    public IActionResult Index()
    {
        ViewData["Title"] = "Sugar Loading Slip Entry";
        
        return View("~/Views/Sales/Activities/SugarLoadingSlipEntry/Index.cshtml");
    }

    #endregion

    #region GetAll

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SugarLoadingSlipListFilterDto filter)
    {
        try
        {
            var data = await _api.GetSugarLoadingSlipsAsync(filter);
            return Json(new { result = data, count = data.Count });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(int productCode, long id)
    {
        try
        {
            var item = await _api.GetSugarLoadingSlipByIdAsync(productCode, id);

            return item is null
                ? NotFound(new { error = "Loading Slip not found." })
                : Json(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetNextNumber

    [HttpGet]
    public async Task<IActionResult> GetNextNumber(int productCode)
    {
        try
        {
            var next = await _api.GetNextSugarLoadingSlipNumberAsync(productCode);
            return Json(new { nextNumber = next });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetPaymentReceiptLookup

    // Pay RECD No + Dataperiod -> party, DO, deal no, agent, advice grades
    [HttpGet]
    public async Task<IActionResult> GetPaymentReceiptLookup(
        int productCode, long paymentReceiptNo, int paymentReceiptDataPeriod)
    {
        try
        {
            var item = await _api.GetSugarLoadingSlipPaymentReceiptLookupAsync(
                productCode, paymentReceiptNo, paymentReceiptDataPeriod);

            return item is null
                ? NotFound(new { error = "Payment Receipt Does Not Exist" })
                : Json(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetDealLookup

    // Deal No (Pay RECD No blank) -> Sale_Advice
    [HttpGet]
    public async Task<IActionResult> GetDealLookup(long dealNo)
    {
        try
        {
            var item = await _api.GetSugarLoadingSlipDealLookupAsync(dealNo);

            return item is null
                ? NotFound(new { error = "Wrong Advice No" })
                : Json(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetDuties

    // Product / Sale Type / Tax Type ke duties
    [HttpGet]
    public async Task<IActionResult> GetDuties(int productCode, int saleType, int taxType)
    {
        try
        {
            var data = await _api.GetSugarLoadingSlipDutiesAsync(productCode, saleType, taxType);
            return Json(new { result = data, count = data.Count });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetParties

    [HttpGet]
    public async Task<IActionResult> GetParties()
    {
        try
        {
            var data = await _api.GetSugarLoadingSlipPartiesAsync();
            return Json(new { result = data, count = data.Count });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetStocks

    [HttpGet]
    public async Task<IActionResult> GetStocks(int productCode, int? gradeCode)
    {
        try
        {
            var data = await _api.GetSugarLoadingSlipStocksAsync(productCode, gradeCode);
            return Json(new { result = data, count = data.Count });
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
    public async Task<IActionResult> Create([FromBody] SugarLoadingSlipCreateDto dto)
    {
        try
        {
            var res = await _api.CreateSugarLoadingSlipAsync(dto);
            return Ok(res);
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
    public async Task<IActionResult> Update(
        int productCode,
        long id,
        [FromBody] SugarLoadingSlipUpdateDto dto)
    {
        try
        {
            var res = await _api.UpdateSugarLoadingSlipAsync(productCode, id, dto);
            return Ok(res);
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
    public async Task<IActionResult> Delete(int productCode, long id)
    {
        try
        {
            var res = await _api.DeleteSugarLoadingSlipAsync(productCode, id);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region Print

    [HttpGet]
    public async Task<IActionResult> Print(int productCode, long id)
    {
        try
        {
            var slip = await _api.GetSugarLoadingSlipByIdAsync(productCode, id);
            if (slip is null) return NotFound("Loading Slip not found.");

            var html = await _view.RenderAsync(
                "~/Views/Sales/Activities/SugarLoadingSlipEntry/SugarLoadingSlipPrint.cshtml", slip);

            var pdf = await PdfHelper.HtmlToPdfAsync(html);
            return File(pdf, "application/pdf");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    #endregion
}
