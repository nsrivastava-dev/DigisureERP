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
[Route("api/sales/master/stock")]
//[HasPermission("MANAGE_SALES_STOCK")]
[Authorize]
public class StockController : ControllerBase
{
    private readonly StockService _service;
    public StockController(StockService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_STOCK", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{stType}/{stProduct}/{stGrade}")]
    //[RequiresPermission("MANAGE_SALES_STOCK", PermissionOp.View)]
    public async Task<IActionResult> GetById(string stType, byte stProduct, byte stGrade)
    {
        var item = await _service.GetByIdAsync(stType, stProduct, stGrade);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_STOCK", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Sales_CreateStockDto dto)
    {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }

    #endregion


    #region Update
    [HttpPost("{stType}/{stProduct}/{stGrade}")]
    //[RequiresPermission("MANAGE_SALES_STOCK", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string stType, byte stProduct, byte stGrade, [FromBody] Sales_UpdateStockDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(stType, stProduct, stGrade, dto);
        return Ok(res);
    }
    #endregion



    #region Delete
    [HttpDelete("{stType}/{stProduct}/{stGrade}")]
    //[RequiresPermission("MANAGE_SALES_STOCK", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string stType, byte stProduct, byte stGrade)
    {
        var res = await _service.DeleteAsync(stType, stProduct, stGrade);
        return Ok(res);
    }
    #endregion




}