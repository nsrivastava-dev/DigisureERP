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
[Route("api/sales/master/validroao")]
//[HasPermission("MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER")]
[Authorize]
public class ValidRoAoController : ControllerBase
{
    private readonly ValidRoAoService _service;
    public ValidRoAoController(ValidRoAoService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Sales_CreateValidRoAoDto dto)
    {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }

    #endregion


    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] Sales_UpdateValidRoAoDto dto)
    {
        var decodedId = Uri.UnescapeDataString(id);
        var res = new CommonResponse();
        res = await _service.UpdateAsync(decodedId, dto);
        return Ok(res);
    }
    #endregion



    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_SALES_VALID_RELEASE_ORDER_ALLOTMENT_ORDER", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var decodedId = Uri.UnescapeDataString(id);
        var res = await _service.DeleteAsync(decodedId);
        return Ok(res);
    }
    #endregion




}