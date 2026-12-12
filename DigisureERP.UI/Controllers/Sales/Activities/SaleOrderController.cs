using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
//============================================================================
namespace DigisureERP.UI.Controllers.Sales.Activities;

[Authorize]
[Module("Sales")]
[Route("sales/activities/sale-order/[action]")]
public class SaleOrderController : Controller
{
    private readonly SalesApiClient _api;

    public SaleOrderController(SalesApiClient api) => _api = api;

    #region Index

    public IActionResult Index()
    {
        ViewData["Title"] = "Sale Order";
        ViewBag.FinancialYearID = HttpContext.Session.GetInt32("FinancialYearID");
        return View("~/Views/sales/activities/saleorder/Index.cshtml");
    }

    #endregion

    #region GetAll

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var FinancialYearID = HttpContext.Session.GetInt32("FinancialYearID");
            var data = await _api.GetSaleOrderAsync(FinancialYearID);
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
    public async Task<IActionResult> GetById(int id, [FromQuery] int DataPeriod)
    {
        try
        {
            var item = await _api.GetSaleOrderByIdAsync(id, DataPeriod);

            return item is null
                ? NotFound(new { error = "Sale Order not found." })
                : Json(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetParties

    // Party dropdown
    [HttpGet]
    public async Task<IActionResult> GetParties()
    {
        try
        {
            var data = await _api.GetSaleOrderPartiesAsync();
            return Json(new { result = data, count = data.Count });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetNextNumber

    [HttpGet]
    public async Task<IActionResult> GetNextNumber()
    {
        try
        {
            var DataPeriod = HttpContext.Session.GetInt32("FinancialYearID");
            var next = await _api.GetNextSaleOrderNumberAsync(DataPeriod);
            return Json(new { nextNumber = next });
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
    public async Task<IActionResult> Create([FromBody] SaleOrderCreateDto dto)
    {
        try
        {
            dto.DataPeriod = HttpContext.Session.GetInt32("FinancialYearID") ?? 0;
            var res = await _api.CreateSaleOrderAsync(dto);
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
        int id,
        int DataPeriod,
        [FromBody] SaleOrderUpdateDto dto)
    {
        try
        {
            var res = await _api.UpdateSaleOrderAsync(id, DataPeriod, dto);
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
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var res = await _api.DeleteSaleOrderAsync(id);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region Send For Approval

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendForApproval(
        int id,
        [FromQuery] int DataPeriod)
    {
        try
        {
            var res = await _api.SendSaleOrderForApproval(id, DataPeriod);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    #endregion
}
