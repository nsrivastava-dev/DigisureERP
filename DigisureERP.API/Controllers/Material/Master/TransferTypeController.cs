using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Material.Master;

using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Material.Master;

[ApiController]
[Route("api/Material/Master/TransferType")]
//[HasPermission("MANAGE_MATERIAL_TRANSFER_TYPE")]
[Authorize]
public class TransferTypeController : ControllerBase
{
    private readonly TransferTypeService _service;
    public TransferTypeController(TransferTypeService service) => _service = service;

    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_EXPENSE_TYPE", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_EXPENSE_TYPE", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MATERIAL_EXPENSE_TYPE", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateTransferTypeDto dto)
    {
        var res = new CommonResponse();
         res = await _service.CreateAsync(dto);
        return Ok(res);
    }


    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_EXPENSE_TYPE", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateTransferTypeDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }


    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_EXPENSE_TYPE", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }


}