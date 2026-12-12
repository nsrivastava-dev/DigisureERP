using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Material.Master;


[ApiController]
[Route("api/masterialcostsetup/department")]
[Authorize]
//[HasPermission("MANAGE_MASTERIAL_COST_SETUP")]

public class DepartmentController : ControllerBase
{
    private readonly DepartmentService _svc;
    public DepartmentController(DepartmentService svc) => _svc = svc;

    [HttpGet]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _svc.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _svc.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.AddAsync(dto);
        return Ok(res);
    }

    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateDepartmentDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.UpdateAsync(id, dto);
        return Ok(res);
    }

    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _svc.DeleteAsync(id);
        return Ok(res);
    }


    //[HttpGet("lookup")]
    //public async Task<IActionResult> GetLookup() => Ok(await _svc.GetLookupAsync());

}


[ApiController]
[Route("api/masterialcostsetup/sections")]
[Authorize]
//[HasPermission("MANAGE_MASTERIAL_COST_SETUP")]
public class SectionsController : ControllerBase
{
    private readonly SectionService _svc;
    public SectionsController(SectionService svc) => _svc = svc;

    [HttpGet]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _svc.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _svc.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateSectionDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.AddAsync(dto);
        return Ok(res);
    }

    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateSectionDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.UpdateAsync(id, dto);
        return Ok(res);
    }

    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _svc.DeleteAsync(id);
        return Ok(res);
    }


}


[ApiController]
[Route("api/masterialcostsetup/station")]
[Authorize]
//[HasPermission("MANAGE_MASTERIAL_COST_SETUP")]
public class StationController : ControllerBase
{
    private readonly StationService _svc;
    public StationController(StationService svc) => _svc = svc;

    [HttpGet]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetAll()
       => Ok(await _svc.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _svc.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateStationDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.AddAsync(dto);
        return Ok(res);
    }

    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateStationDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.UpdateAsync(id, dto);
        return Ok(res);
    }

    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _svc.DeleteAsync(id);
        return Ok(res);
    }

}


[ApiController]
[Route("api/masterialcostsetup/ccentre")]
[Authorize]
//[HasPermission("MANAGE_MASTERIAL_COST_SETUP")]
public class CCentreController : ControllerBase
{
    private readonly CCentreService _svc;
    public CCentreController(CCentreService svc) => _svc = svc;

    [HttpGet]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetAll()
        => Ok(await _svc.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.View)]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _svc.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }
    [HttpPost]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateCCentreDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.AddAsync(dto);
        return Ok(res);
    }

    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateCCentreDto dto)
    {
        var res = new CommonResponse();
        res = await _svc.UpdateAsync(id, dto);
        return Ok(res);
    }

    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MASTERIAL_COST_SETUP", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string id)
    {
        var res = await _svc.DeleteAsync(id);
        return Ok(res);
    }

}

