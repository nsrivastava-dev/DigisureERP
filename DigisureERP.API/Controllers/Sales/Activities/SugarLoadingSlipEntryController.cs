using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Services.Sales.Activities;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers===============================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 16 Oct 2026
//============================================================================
namespace DigisureERP.API.Controllers.Sales.Activities;

[ApiController]
[Route("api/sales/activities/sugar-loading-slip")]
//[HasPermission("MANAGE_SALES_SUGAR_LOADING_SLIP")]
[Authorize]
public class SugarLoadingSlipEntryController : ControllerBase
{
    private readonly SugarLoadingSlipEntryService _service;
    public SugarLoadingSlipEntryController(SugarLoadingSlipEntryService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.View)]
    public async Task<IActionResult> GetAll([FromQuery] SugarLoadingSlipListFilterDto filter)
        => Ok(await _service.GetAllAsync(filter));
    #endregion

    #region GetNextNumber
    // Literal route, "{productCode}/{id}" se pehle match hota hai
    [HttpGet("next-number")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.Add)]
    public async Task<IActionResult> GetNextNumber([FromQuery] int productCode)
        => Ok(new { nextNumber = await _service.GetNextNumberAsync(productCode) });
    #endregion

    #region GetPaymentReceiptLookup
    // Pay RECD No + Dataperiod -> party, DO, deal no, agent, advice grades
    [HttpGet("lookup/payment-receipt")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.View)]
    public async Task<IActionResult> GetPaymentReceiptLookup(
        [FromQuery] int productCode,
        [FromQuery] long paymentReceiptNo,
        [FromQuery] int paymentReceiptDataPeriod)
    {
        var item = await _service.GetPaymentReceiptLookupAsync(productCode, paymentReceiptNo, paymentReceiptDataPeriod);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region GetDealLookup
    // Deal No (jab Pay RECD No blank ho) -> Sale_Advice
    [HttpGet("lookup/deal")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.View)]
    public async Task<IActionResult> GetDealLookup([FromQuery] long dealNo)
    {
        var item = await _service.GetDealLookupAsync(dealNo);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region GetDuties
    // Product_Codes + Duties (product / sale type / tax type)
    [HttpGet("duties")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.View)]
    public async Task<IActionResult> GetDuties(
        [FromQuery] int productCode, [FromQuery] int saleType, [FromQuery] int taxType)
        => Ok(await _service.GetDutyMasterAsync(productCode, saleType, taxType));
    #endregion

    #region GetParties
    // Party / Agent / Ship To / Organisation / Transporter dropdown
    [HttpGet("lookup/parties")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.View)]
    public async Task<IActionResult> GetParties() => Ok(await _service.GetPartiesAsync());
    #endregion

    #region GetStocks
    // Stock Location dropdown (product + grade ke hisaab se)
    [HttpGet("lookup/stocks")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.View)]
    public async Task<IActionResult> GetStocks([FromQuery] int productCode, [FromQuery] int? gradeCode)
        => Ok(await _service.GetStocksAsync(productCode, gradeCode));
    #endregion

    #region GetById
    [HttpGet("{productCode:int}/{id:long}")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.View)]
    public async Task<IActionResult> GetById(int productCode, long id)
    {
        var item = await _service.GetByIdAsync(productCode, id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] SugarLoadingSlipCreateDto dto)
    {
        var res = await _service.CreateAsync(dto);
        return Ok(res);
    }

    #endregion

    #region Update

    [HttpPost("{productCode:int}/{id:long}")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.Edit)]
    public async Task<IActionResult> Update(
        int productCode,
        long id,
        [FromBody] SugarLoadingSlipUpdateDto dto)
    {
        var res = await _service.UpdateAsync(productCode, id, dto);
        return Ok(res);
    }

    #endregion

    #region Delete

    [HttpDelete("{productCode:int}/{id:long}")]
    //[RequiresPermission("MANAGE_SALES_SUGAR_LOADING_SLIP", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int productCode, long id)
    {
        var res = await _service.DeleteAsync(productCode, id);
        return Ok(res);
    }

    #endregion
}
