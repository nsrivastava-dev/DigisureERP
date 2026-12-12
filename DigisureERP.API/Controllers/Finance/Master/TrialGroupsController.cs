using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.Services.Finance.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Finance.Master;

[ApiController]
[Route("api/Finance/Master/TrialGroups")]
//[HasPermission("MANAGE_FINANCE_TRIAL_GROUPS")]
[Authorize]
public class TrialGroupsController : ControllerBase
{
    private readonly TrialGroupsService _service;
    public TrialGroupsController(TrialGroupsService service) => _service = service;

    [HttpGet]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_GROUPS", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpPost]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_GROUPS", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateTrialGroupDto dto)
        => Ok(await _service.CreateAsync(dto));

    [HttpPut("{code}")]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_GROUPS", PermissionOp.Edit)]
    public async Task<IActionResult> Update(string code, [FromBody] UpdateTrialGroupDto dto)
        => Ok(await _service.UpdateAsync(code, dto));

    [HttpDelete("{code}")]
    //[RequiresPermission("MANAGE_FINANCE_TRIAL_GROUPS", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(string code)
    {
        var response = await _service.DeleteAsync(code);
        return Ok(response);
    }
}
