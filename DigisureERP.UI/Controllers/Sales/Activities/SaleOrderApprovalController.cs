using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================UI@Controllers================================
// SaleAdviceApprovalController (UI)
//============================================================================
namespace DigisureERP.UI.Controllers.Sales.Activities;

[Authorize]
[Module("Sales")]
[Route("sales/activities/sale-order-approval/[action]")]
public class SaleOrderApprovalController : Controller
{
    private readonly SalesApiClient _api;

    public SaleOrderApprovalController(SalesApiClient api) => _api = api;

    private string CurrentUserName
        => User.FindFirst("UserName")?.Value
           ?? User.Identity?.Name
           ?? string.Empty;

    #region Index

    public IActionResult Index()
    {
        ViewData["Title"] = "Sale Order Approval";
        ViewBag.FinancialYearID = HttpContext.Session.GetInt32("FinancialYearID");
        return View("~/Views/Sales/Activities/SaleOrderApproval/Index.cshtml");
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
            var data = await _api.GetSaleOrderApprovalAsync(DataPeriod, UserID);
            return Json(new { result = data, count = data.Count });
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
    public async Task<IActionResult> Approve([FromBody] SaleOrderApproveDto dto)
    {
        try
        {
            dto.ApprovedBy = CurrentUserName;
        

            var res = await _api.ApproveSaleOrderAsync(dto);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion
}
