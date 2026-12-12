using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Gate.Master;
using DigisureERP.Application.Services.Finance.Master;
using DigisureERP.Application.Services.Gate.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Gate.Master
{
    [ApiController]
    [Route("api/Gate/Master/supplier")]
    //[HasPermission("MANAGE_GATE_SUPPLIER")]
    [Authorize]
    public class Gate_SupplierController : ControllerBase
    {
        private readonly Gate_SupplierService _service;
        public Gate_SupplierController(Gate_SupplierService service) => _service = service;

        [HttpGet]
        //[RequiresPermission("MANAGE_GATE_SUPPLIER", PermissionOp.View)]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        //[RequiresPermission("MANAGE_GATE_SUPPLIER", PermissionOp.View)]
        public async Task<IActionResult> GetById(string id)
        {
            var item = await _service.GetByIdAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        //[RequiresPermission("MANAGE_GATE_SUPPLIER", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] Gate_CreateSupplierDto dto)
        {
            var res = new CommonResponse();
            res = await _service.CreateAsync(dto);
            return Ok(res);
        }


        [HttpPost("{id}")]
        //[RequiresPermission("MANAGE_GATE_SUPPLIER", PermissionOp.Edit)]
        public async Task<IActionResult> Update(string id, [FromBody] Gate_UpdateSupplierDto dto)
        {
            var res = new CommonResponse();
            res = await _service.UpdateAsync(id, dto);
            return Ok(res);
        }


        [HttpDelete("{id}")]
        //[RequiresPermission("MANAGE_GATE_SUPPLIER", PermissionOp.Delete)]
        public async Task<IActionResult> Delete(string id)
        {
            var res = new CommonResponse();
            res = await _service.DeleteAsync(id);
            return Ok(res);
        }
    }
}
