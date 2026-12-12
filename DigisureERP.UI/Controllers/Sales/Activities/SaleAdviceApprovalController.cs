using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 12 Nov 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Sales.Activities;

[Authorize]
[Module("Sales")]
[Route("sales/activities/sale-advice-approval/[action]")]
public class SaleAdviceApprovalController : Controller
{
    private readonly SalesApiClient _api;

    public SaleAdviceApprovalController(SalesApiClient api) => _api = api;

    // Login user ka naam. Agar aapke login mein alag claim hai to "UserName" badal do.
    private string CurrentUserName
        => User.FindFirst("UserName")?.Value
           ?? User.Identity?.Name
           ?? string.Empty;

    #region Index

    public IActionResult Index()
    {
        ViewData["Title"] = "Sale Advice Approval";
        return View("~/Views/Sales/Activities/SaleAdviceApproval/Index.cshtml");
    }

    #endregion

    #region GetAll

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var DataPeriod = HttpContext.Session.GetInt32("FinancialYearID");
            var UserID = HttpContext.Session.GetInt32("UserID");
            var data = await _api.GetSaleAdviceApprovalAsync(DataPeriod, UserID);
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
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var item = await _api.GetSaleAdviceApprovalByIdAsync(id);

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

    #region Approve

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve([FromBody] SaleAdviceApproveDto dto)
    {
        try
        {
            // Browser ki value ignore, login user ka naam server se
            dto.ApprovedBy = CurrentUserName;
         
            var res = await _api.ApproveSaleAdviceAsync(dto);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion
}