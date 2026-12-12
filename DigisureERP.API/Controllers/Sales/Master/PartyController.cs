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
[Route("api/sales/master/party")]
//[HasPermission("MANAGE_SALES_PARTY")]
[Authorize]
public class PartyController : ControllerBase
{
    private readonly PartyService _service;
    public PartyController(PartyService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_PARTY", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_SALES_PARTY", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_PARTY", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Sales_CreatePartyDto dto)
    {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }

    #endregion

    #region Update
    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_SALES_PARTY", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] Sales_UpdatePartyDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }
    #endregion


    #region Delete
    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_SALES_PARTY", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }
    #endregion  


}