using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Material.Master;

[ApiController]
[Route("api/Material/Master/Location")]
//[HasPermission("MANAGE_MATERIAL_LOCATION")]
[Authorize]
public class LocationController : ControllerBase
{
    private readonly LocationService _service;
    public LocationController(LocationService service) => _service = service;

    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_LOCATION", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_LOCATION", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MATERIAL_LOCATION", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateLocationDto dto)
    {
        var res = new CommonResponse();
         res = await _service.CreateAsync(dto);
        return Ok(res);
    }


    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_LOCATION", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLocationDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }


    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_LOCATION", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }


}