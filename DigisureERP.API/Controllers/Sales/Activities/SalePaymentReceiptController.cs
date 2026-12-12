using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Services.Sales.Activities;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers===============================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 13 Oct 2026
//============================================================================
namespace DigisureERP.API.Controllers.Sales.Activities;

[ApiController]
[Route("api/sales/activities/payment-receipt")]
//[HasPermission("MANAGE_SALES_PAYMENT_RECEIPT")]
[Authorize]
public class SalePaymentReceiptController : ControllerBase
{
    private readonly SalePaymentReceiptService _service;
    public SalePaymentReceiptController(SalePaymentReceiptService service) => _service = service;

    #region Get
    // Filters query string se: ?dataPeriod=501&fromDate=...&toDate=...&partyFrom=...&advNo=...
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_PAYMENT_RECEIPT", PermissionOp.View)]
    public async Task<IActionResult> GetAll([FromQuery] SalePaymentReceiptFilterDto filter)
        => Ok(await _service.GetAllAsync(filter));
    #endregion

    #region GetNextNumber
    // Literal route, "{dataPeriod}/{number}" se pehle match hota hai
    [HttpGet("next-number")]
    //[RequiresPermission("MANAGE_SALES_PAYMENT_RECEIPT", PermissionOp.Add)]
    public async Task<IActionResult> GetNextNumber([FromQuery] short dataPeriod)
        => Ok(new { nextNumber = await _service.GetNextNumberAsync(dataPeriod) });
    #endregion

    #region GetAdviceInfo
    [HttpGet("advice-info")]
    //[RequiresPermission("MANAGE_SALES_PAYMENT_RECEIPT", PermissionOp.View)]
    public async Task<IActionResult> GetAdviceInfo([FromQuery] int adviceNo)
    {
        var info = await _service.GetAdviceInfoAsync(adviceNo);
        return info is null ? NotFound() : Ok(info);
    }
    #endregion

    #region GetById
    [HttpGet("{dataPeriod}/{number}")]
    //[RequiresPermission("MANAGE_SALES_PAYMENT_RECEIPT", PermissionOp.View)]
    public async Task<IActionResult> GetById(short dataPeriod, int number)
    {
        var item = await _service.GetByIdAsync(dataPeriod, number);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_PAYMENT_RECEIPT", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] SalePaymentReceiptCreateDto dto)
    {
        var res = await _service.CreateAsync(dto);
        return Ok(res);
    }

    #endregion

    #region Update

    [HttpPost("{dataPeriod}/{number}")]
    //[RequiresPermission("MANAGE_SALES_PAYMENT_RECEIPT", PermissionOp.Edit)]
    public async Task<IActionResult> Update(
        short dataPeriod,
        int number,
        [FromBody] SalePaymentReceiptUpdateDto dto)
    {
        var res = await _service.UpdateAsync(dataPeriod, number, dto);
        return Ok(res);
    }

    #endregion

    #region Delete

    [HttpDelete("{dataPeriod}/{number}")]
    //[RequiresPermission("MANAGE_SALES_PAYMENT_RECEIPT", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(short dataPeriod, int number)
    {
        var res = await _service.DeleteAsync(dataPeriod, number);
        return Ok(res);
    }

    #endregion
}
