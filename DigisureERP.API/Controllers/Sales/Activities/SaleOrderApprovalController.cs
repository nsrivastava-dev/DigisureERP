using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Sales.Activities;
using DigisureERP.Application.Services.Sales.Activities;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Sales.Activities;

[ApiController]
[Route("api/sales/activities/sale-order-approval")]
[Authorize]
//[HasPermission("MANAGE_SALES_SALE_ORDER_APPROVAL")]
public class SaleOrderApprovalController : ControllerBase
{
    private readonly SaleOrderApprovalService _service;
    public SaleOrderApprovalController(SaleOrderApprovalService service) => _service = service;

    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_SALE_ORDER_APPROVAL", PermissionOp.View)]
    public async Task<IActionResult> GetAll(int? DataPeriod, int UserID) => Ok(await _service.GetAllAsync(DataPeriod, UserID));

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_SALE_ORDER_APPROVAL", PermissionOp.Edit)]
    public async Task<IActionResult> Approve([FromBody] SaleOrderApproveDto dto)
        => Ok(await _service.ApproveAsync(dto));

}
