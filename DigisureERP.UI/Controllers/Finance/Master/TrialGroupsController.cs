using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Master;

[Authorize]
[Module("Finance")]
[Route("Finance/Master/TrialGroups/[action]")]
public class TrialGroupsController : Controller
{
    private readonly DigisureERPApiClient _api;
    public TrialGroupsController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index() => View("~/Views/Finance/Master/TrialGroups/Index.cshtml");

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetTrialGroupsAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpGet]
    public async Task<IActionResult> GetBsplHeads()
    {
        var data = await _api.GetBsplHeadsAsync();
        return Json(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateTrialGroupDto dto)
    {
        try { return Ok(await _api.CreateTrialGroupAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPut]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string code, [FromBody] UpdateTrialGroupDto dto)
    {
        try { return Ok(await _api.UpdateTrialGroupAsync(code, dto)); }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        try 
        {
           var res = await _api.DeleteTrialGroupAsync(code);
            return Ok(res);
         }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
