using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

//==============================UI@Controllers================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Sales.Activities;

[Authorize]
[Module("Sales")]
[Route("sales/activities/payment-receipt/[action]")]
public class SalePaymentReceiptController : Controller
{
    private readonly SalesApiClient _api;

    public SalePaymentReceiptController(SalesApiClient api) => _api = api;

    #region Index

    //public IActionResult Index()
    //{
    //    ViewData["Title"] = "Payment Receipt";
    //    return View("~/Views/Sales/Activities/SalePaymentReceipt/Index.cshtml");
    //}

    public IActionResult Index()
    {
        ViewData["Title"] = "Payment Receipt";

        ViewBag.FinancialYearID = HttpContext.Session.GetInt32("FinancialYearID");

        return View("~/Views/Sales/Activities/SalePaymentReceipt/Index.cshtml");
    }
    #endregion

    #region GetAll

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SalePaymentReceiptFilterDto filter)
    {
        try
        {
            var data = await _api.GetSalePaymentReceiptAsync(filter);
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
    public async Task<IActionResult> GetById(short dataPeriod, int number)
    {
        try
        {
            var item = await _api.GetSalePaymentReceiptByIdAsync(dataPeriod, number);

            return item is null
                ? NotFound(new { error = "Payment Receipt not found." })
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
    public async Task<IActionResult> GetNextNumber(short dataPeriod)
    {
        try
        {
            var next = await _api.GetNextSalePaymentReceiptNumberAsync(dataPeriod);
            return Json(new { nextNumber = next });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region Create

    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Create([FromBody] SalePaymentReceiptCreateDto dto)
    //{
    //    try
    //    {
    //        var res = await _api.CreateSalePaymentReceiptAsync(dto);
    //        return Ok(res);
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new { error = ex.Message });
    //    }
    //}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] SalePaymentReceiptCreateDto dto)
    {
        try
        {
            var financialYearId = HttpContext.Session.GetInt32("FinancialYearID");

            if (!financialYearId.HasValue || financialYearId.Value <= 0)
                return BadRequest(new { error = "Financial Year not found in session." });

            dto.DataPeriod = (short)financialYearId.Value;
            dto.SaleAdviceDataPeriod ??= (short)financialYearId.Value;

            var res = await _api.CreateSalePaymentReceiptAsync(dto);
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
        short dataPeriod,
        int number,
        [FromBody] SalePaymentReceiptUpdateDto dto)
    {
        try
        {
            var res = await _api.UpdateSalePaymentReceiptAsync(dataPeriod, number, dto);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    //#region GetAdviceInfo

    //[HttpGet]
    //public async Task<IActionResult> GetAdviceInfo(int adviceNo)
    //{
    //    try
    //    {
    //        var info = await _api.GetSalePaymentReceiptAdviceInfoAsync(adviceNo);

    //        return info is null
    //            ? NotFound(new { error = "Sale Advice / Deal-SO not found." })
    //            : Json(info);
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new { error = ex.Message });
    //    }
    //}

    //#endregion

    #region Delete

    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short dataPeriod, int number)
    {
        try
        {
            var res = await _api.DeleteSalePaymentReceiptAsync(dataPeriod, number);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    [HttpGet]
    public IActionResult GetCurrentDataPeriod()
    {
        var financialYearId = HttpContext.Session.GetInt32("FinancialYearID");

        if (!financialYearId.HasValue || financialYearId.Value <= 0)
            return BadRequest(new { error = "Financial Year not found in session." });

        return Json(new { dataPeriod = financialYearId.Value });
    }

    #region CheckVoucherDetailForPaymentReceipt

    [HttpGet]
    public async Task<IActionResult> CheckVoucherDetailForPaymentReceipt(int VoucherDataPeriod, string VoucherType, int VoucherNumber, int VoucherSerialNumber)
    {
        try
        {
            var item = await _api.CheckVoucherDetailForPaymentReceipt(VoucherDataPeriod, VoucherType, VoucherNumber, VoucherSerialNumber);

            return item is null
                ? NotFound(new { error = "Voucher Detail not found." })
                : Json(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region Load Form || 25.11.2026
    [AllowAnonymous]
    [HttpPost]
    public IActionResult LoadForm([FromBody] SalePaymentReceiptCreateDto model)
    {
        if (model == null)
            return BadRequest(new { error = "Request model is required." });

        // Initial JSON data for Payment Receipt form
        ViewBag.InitialPaymentReceipt = model;

        // Financial Year / Data Period
        ViewBag.FinancialYearID =
            HttpContext.Session.GetInt32("FinancialYearID");

        return PartialView(
            "~/Views/Sales/Activities/SalePaymentReceipt/_PaymentReceiptForm.cshtml",
            model
        );
    }
    #endregion
}
