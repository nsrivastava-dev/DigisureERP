    using DigisureERP.API.Authorization;
    using DigisureERP.Application.DTOs.Sales.Activities;
    using DigisureERP.Application.Services.Sales.Activities;
    using DigisureERP.Domain.Constants;
    using DigisureERP.Domain.Entities;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    //==============================API@Controllers===============================
    //== AUTHOR NAME : GAURAV SHUKLA
    //== CREATE DATE : 06 Oct 2026
    //============================================================================
    namespace DigisureERP.API.Controllers.Sales.Activities;

    [ApiController]
    [Route("api/sales/activities/sale-order")]
//[HasPermission("MANAGE_SALES_SALE_ORDER")]
[Authorize]
public class SaleOrderController : ControllerBase
    {
        private readonly SaleOrderService _service;
        public SaleOrderController(SaleOrderService service) => _service = service;

        #region Get
        [HttpGet]
    //[RequiresPermission("MANAGE_SALES_SALE_ORDER", PermissionOp.View)

    public async Task<IActionResult> GetAll(int FinancialYearID) => Ok(await _service.GetAllAsync(FinancialYearID));
    #endregion

    #region GetNextNumber
    [HttpGet("next-number")]
    //[RequiresPermission("MANAGE_SALES_SALE_ORDER", PermissionOp.Add)]
    public async Task<IActionResult> GetNextNumber(int DataPeriod)
        => Ok(new { nextNumber = await _service.GetNextNumberAsync(DataPeriod) });
    #endregion
    [HttpGet("parties")]
    public async Task<IActionResult> GetParties() => Ok(await _service.GetPartiesAsync());
    #region GetById
    [HttpGet("{id}")]

    //[RequiresPermission("MANAGE_SALES_SALE_ORDER", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id, int DataPeriod)
    {
        var item = await _service.GetByIdAsync(id, DataPeriod);
        return item is null ? NotFound() : Ok(item);
        }
        #endregion

        #region Create

        [HttpPost]
        //[RequiresPermission("MANAGE_SALES_SALE_ORDER", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] SaleOrderCreateDto dto)
        {
            var res = await _service.CreateAsync(dto);
            return Ok(res);
        }

        #endregion

        #region Update

        [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_SALES_SALE_ORDER", PermissionOp.Edit)]
        public async Task<IActionResult> Update(int id, int DataPeriod, [FromBody] SaleOrderUpdateDto dto)
        => Ok(await _service.UpdateAsync(id, DataPeriod, dto));

    #endregion

    #region Delete

    [HttpDelete("{id}")]
        //[RequiresPermission("MANAGE_SALES_SALE_ORDER", PermissionOp.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _service.DeleteAsync(id);
            return Ok(res);
        }

    #endregion
    [HttpPost("SendForApproval")]
    public async Task<IActionResult> SendForApproval(int id, int DataPeriod)
     => Ok(await _service.SendForApproval(id, DataPeriod));

}