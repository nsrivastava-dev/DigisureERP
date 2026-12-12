using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Services.Sales.Activities;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//==============================API@Controllers===============================
//== AUTHOR NAME : GAURAV SHUKLA
//== CREATE DATE : 12 Nov 2026
//============================================================================
namespace DigisureERP.API.Controllers.Sales.Activities;

[ApiController]
[Route("api/sales/activities/sale-advice-approval")]
[Authorize]
//[HasPermission("MANAGE_SALES_SALE_ADVICE_APPROVAL")]
public class SaleAdviceApprovalController : ControllerBase
{
    private readonly SaleAdviceApprovalService _service;
    public SaleAdviceApprovalController(SaleAdviceApprovalService service) => _service = service;

    #region GetAll
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE_APPROVAL", PermissionOp.View)]
    public async Task<IActionResult> GetAll(int? DataPeriod,int UserID) => Ok(await _service.GetAllAsync(DataPeriod, UserID));

    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE_APPROVAL", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Approve
    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE_APPROVAL", PermissionOp.Edit)]
    public async Task<IActionResult> Approve([FromBody] SaleAdviceApproveDto dto)
        => Ok(await _service.ApproveAsync(dto));
    #endregion
}