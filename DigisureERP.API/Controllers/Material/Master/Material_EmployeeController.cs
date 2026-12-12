using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Material.Master;

using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Material.Master;

[ApiController]
[Route("api/Material/Master/Employee")]
//[HasPermission("MANAGE_MATERIAL_EMPLOYEE")]
[Authorize]
public class Material_EmployeeController : ControllerBase
{
    private readonly Material_EmployeeService _service;
    public Material_EmployeeController(Material_EmployeeService service) => _service = service;

    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_EMPLOYEE", PermissionOp.View)]
    public async Task<IActionResult> GetAllMaterialEmployee() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_EMPLOYEE", PermissionOp.View)]
    public async Task<IActionResult> GetMaterialEmployeeById(string id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MATERIAL_EMPLOYEE", PermissionOp.Add)]
    public async Task<IActionResult> CreateMaterialEmployee([FromBody] Material_CreateEmployeeDto dto)
    {
        var res = new CommonResponse();
         res = await _service.CreateAsync(dto);
        return Ok(res);
    }


    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_EMPLOYEE", PermissionOp.Edit)]
    public async Task<IActionResult> UpdateMaterialEmployee(string id, [FromBody] Material_UpdateEmployeeDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }


    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_EMPLOYEE", PermissionOp.Delete)]
    public async Task<IActionResult> DeleteMaterialEmployee(string id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }


}