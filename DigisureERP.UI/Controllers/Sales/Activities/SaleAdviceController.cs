using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 06 Oct 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Sales.Activities;

[Authorize]
[Module("Sales")]
[Route("sales/activities/sale-advice/[action]")]
public class SaleAdviceController : Controller
{
    private readonly SalesApiClient _api;

    public SaleAdviceController(SalesApiClient api) => _api = api;

    #region Index

    public IActionResult Index()
    {
        ViewData["Title"] = "Sale Advice";
        ViewBag.FinancialYearID = HttpContext.Session.GetInt32("FinancialYearID");
        // NOTE: folder ka naam disk par bhi bilkul yahi (saleadvice) rakho, Linux par case-sensitive hota hai
        return View("~/Views/sales/activities/saleadvice/Index.cshtml");
    }

    #endregion

    #region GetAll

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var FinancialYearID = HttpContext.Session.GetInt32("FinancialYearID");
            var data = await _api.GetSaleAdviceAsync(FinancialYearID);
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
            
            var item = await _api.GetSaleAdviceByIdAsync(id, DataPeriod);

            return item is null
                ? NotFound(new { error = "Sale Advice not found." })
                : Json(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region GetAgents

    // Agent dropdown: sirf Party Type 'A'
    [HttpGet]
    public async Task<IActionResult> GetAgents()
    {
        try
        {
            var data = await _api.GetSaleAdviceAgentsAsync();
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
            var next = await _api.GetNextSaleAdviceNumberAsync(DataPeriod);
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
    public async Task<IActionResult> Create([FromBody] SaleAdviceCreateDto dto)
    {
        try
        {
            dto.DataPeriod = HttpContext.Session.GetInt32("FinancialYearID");
            var res = await _api.CreateSaleAdviceAsync(dto);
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
        [FromBody] SaleAdviceUpdateDto dto)
    {
        try
        {
            var res = await _api.UpdateSaleAdviceAsync(id, DataPeriod, dto);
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
            var res = await _api.DeleteSaleAdviceAsync(id);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion

    #region Send Advice For Approval
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendAdviceForApproval(
    int id,
    [FromQuery] int DataPeriod)
    {
        try
        {
            var res = await _api.SendAdviceForApproval(id, DataPeriod);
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
