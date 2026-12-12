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
[Route("api/sales/master/product")]
//[HasPermission("MANAGE_SALES_PRODUCT")]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly ProductService _service;
    public ProductController(ProductService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_PRODUCT", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT", PermissionOp.View)]
    public async Task<IActionResult> GetById(byte id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_PRODUCT", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Sales_CreateProductDto dto)
    {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }

    #endregion


    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT", PermissionOp.Edit)]
    public async Task<IActionResult> Update(byte id, [FromBody] Sales_UpdateProductDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }
    #endregion



    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(byte id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }
    #endregion




}