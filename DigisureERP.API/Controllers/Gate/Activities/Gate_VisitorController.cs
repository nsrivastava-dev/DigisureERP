using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Gate.Activities;
using DigisureERP.Application.Services.Gate.Activities;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Gate.Activities
{
    [ApiController]
    [Route("api/Gate/Activities/visitor")]
    //[HasPermission("MANAGE_GATE_VISITOR")]
    [Authorize]
    public class Gate_VisitorController : ControllerBase
    {
        private readonly Gate_VisitorService _service;

        public Gate_VisitorController(Gate_VisitorService service)
        {
            _service = service;
        }
            
        [HttpGet]
        //[RequiresPermission("MANAGE_GATE_VISITOR", PermissionOp.View)]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        //[RequiresPermission("MANAGE_GATE_VISITOR", PermissionOp.View)]
        public async Task<IActionResult> GetById(decimal id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        //[RequiresPermission("MANAGE_GATE_VISITOR", PermissionOp.Add)]
        public async Task<IActionResult> Create([FromBody] Gate_CreateVisitorDto dto)
        {
            CommonResponse res = await _service.CreateAsync(dto);
            return Ok(res);
        }

        [HttpPost("{id}")]
        //[RequiresPermission("MANAGE_GATE_VISITOR", PermissionOp.Edit)]
        public async Task<IActionResult> Update(decimal id, [FromBody] Gate_UpdateVisitorDto dto)
        {
            CommonResponse res = await _service.UpdateAsync(id, dto);
            return Ok(res);
        }

        [HttpDelete("{id}")]
        //[RequiresPermission("MANAGE_GATE_VISITOR", PermissionOp.Delete)]
        public async Task<IActionResult> Delete(decimal id)
        {
            CommonResponse res = await _service.DeleteAsync(id);
            return Ok(res);
        }
    }
}