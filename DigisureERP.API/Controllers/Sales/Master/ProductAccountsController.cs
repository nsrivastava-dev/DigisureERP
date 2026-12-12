using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.Services.Sales.Master;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.API.Controllers.Sales.Master;
[ApiController]
[Route("api/sales/master/productaccounts")]
//[HasPermission("MANAGE_SALES_PRODUCT_ACCOUNTS")]
[Authorize]
public class ProductAccountsController : ControllerBase
{
    private readonly ProductAccountsService _service;
    public ProductAccountsController(ProductAccountsService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_ACCOUNTS", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{paType}/{paSaleType}/{paFree}/{paSeason}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_ACCOUNTS", PermissionOp.View)]
    public async Task<IActionResult> GetById(byte paType, byte paSaleType, bool paFree, string paSeason)
    {
        var item = await _service.GetByIdAsync(paType, paSaleType, paFree, paSeason);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_ACCOUNTS", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Sales_CreateProductAccountsDto dto)
    {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }
    #endregion


    #region Update
    [HttpPost("{paType}/{paSaleType}/{paFree}/{paSeason}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_ACCOUNTS", PermissionOp.Edit)]
    public async Task<IActionResult> Update(byte paType, byte paSaleType, bool paFree, string paSeason, [FromBody] Sales_UpdateProductAccountsDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(paType, paSaleType, paFree, paSeason, dto);
        return Ok(res);
    }
    #endregion



    #region Delete
    [HttpDelete("{paType}/{paSaleType}/{paFree}/{paSeason}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_ACCOUNTS", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(byte paType, byte paSaleType, bool paFree, string paSeason)
    {
        var res= await _service.DeleteAsync(paType, paSaleType, paFree, paSeason);
        return Ok(res);
    }
    #endregion




}