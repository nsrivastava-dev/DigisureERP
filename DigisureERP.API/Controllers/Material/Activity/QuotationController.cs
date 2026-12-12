using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Services.MATERIAL.Activity;
using DigisureERP.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.MATERIAL.Activity;

[ApiController]
[Route("api/MATERIAL/Activity/Quotation")]
[Authorize]
//[HasPermission("MANAGE_MATERIAL_QUOTATION")]
public class QuotationController : ControllerBase
{
    private readonly QuotationService _service;
    public QuotationController(QuotationService service) => _service = service;

    [HttpPost("list")]
    //[RequiresPermission("MANAGE_MATERIAL_QUOTATION", PermissionOp.View)]
    public async Task<IActionResult> GetList([FromBody] QuotationFilterDto filter)
        => Ok(await _service.GetListAsync(filter));

    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_QUOTATION", PermissionOp.View)]
    public async Task<IActionResult> Get([FromQuery] short dataPeriod, [FromQuery] string suppCode, [FromQuery] string quotNo)
    {
        var dto = await _service.GetAsync(dataPeriod, suppCode, quotNo);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MATERIAL_QUOTATION", PermissionOp.Add)]
    public async Task<IActionResult> Save([FromBody] QuotationSaveDto dto)
    {
        var rows = await _service.SaveAsync(dto);
        return Ok(new { success = true, rows });
    }

    [HttpPut]
    //[RequiresPermission("MANAGE_MATERIAL_QUOTATION", PermissionOp.Edit)]
    public async Task<IActionResult> Update([FromBody] QuotationSaveDto dto)
    {
        var rows = await _service.SaveAsync(dto);
        return Ok(new { success = true, rows });
    }

    [HttpDelete]
    //[RequiresPermission("MANAGE_MATERIAL_QUOTATION", PermissionOp.Delete)]
    public async Task<IActionResult> Delete([FromQuery] short dataPeriod, [FromQuery] string suppCode, [FromQuery] string quotNo)
    {
        var rows = await _service.DeleteAsync(dataPeriod, suppCode, quotNo);
        return Ok(new { success = true, rows });
    }
}
