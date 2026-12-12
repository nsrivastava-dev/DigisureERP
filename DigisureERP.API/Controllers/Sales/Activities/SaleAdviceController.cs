using DigisureERP.API.Authorization;
using DigisureERP.API.Middleware;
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
[Route("api/sales/activities/sale-advice")]
[Authorize]
//[HasPermission("MANAGE_SALES_SALE_ADVICE")]
public class SaleAdviceController : ControllerBase
{
    private readonly SaleAdviceService _service;
    public SaleAdviceController(SaleAdviceService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.View)]
    public async Task<IActionResult> GetAll(int FinancialYearID) => Ok(await _service.GetAllAsync(FinancialYearID));
    #endregion

    #region GetAgents
    // Sirf Party Type 'A' wali parties
    [HttpGet("agents")]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.View)]
    public async Task<IActionResult> GetAgents() => Ok(await _service.GetAgentsAsync());
    #endregion

    #region GetNextNumber
    // Literal route, "{id}" se pehle match hota hai
    [HttpGet("next-number")]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.Add)]
    public async Task<IActionResult> GetNextNumber(int DataPeriod)
        => Ok(new { nextNumber = await _service.GetNextNumberAsync(DataPeriod) });
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id , int DataPeriod)
    {
        var item = await _service.GetByIdAsync(id, DataPeriod);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] SaleAdviceCreateDto dto)
    {
        dto.CreatedBy = Convert.ToInt32(User.GetEmployeeId());   
        var res = await _service.CreateAsync(dto);
        return Ok(res);
    }

    #endregion

    #region Update

    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.Edit)]
    public async Task<IActionResult> Update(
        int id
         , int DataPeriod,
        [FromBody] SaleAdviceUpdateDto dto)
    {
        var res = await _service.UpdateAsync(id, DataPeriod, dto);
        return Ok(res);
    }

    #endregion

    #region Delete

    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }

    #endregion

    #region Send Advice for Approval
    [HttpPost("SendAdviceForApproval")]
    //[RequiresPermission("MANAGE_SALES_SALE_ADVICE", PermissionOp.Edit)]
    public async Task<IActionResult> SendAdviceForApproval(
        int id, int DataPeriod)
    {
        var res = await _service.SendAdviceForApproval(id, DataPeriod);
        return Ok(res);
    }
    #endregion
}
