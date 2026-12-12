
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Sales.Master;

[Authorize]
[Module("Sales")]
[Route("Sales/Master/PartyType/[action]")]
public class PartyTypeController : Controller
{
    private readonly DigisureERPApiClient _api;
    public PartyTypeController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "PartyType";
        return View("~/Views/Sales/Master/PartyType/Index.cshtml");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetPartyTypeAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreatePartyTypeDto dto)
    {
        try {
            var res = new CommonResponse();
            res = await _api.CreatePartyTypeAsync(dto);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string id, [FromBody] UpdatePartyTypeDto dto)
    {
        try {
            var res = new CommonResponse();
            res=  await _api.UpdatePartyTypeAsync(id, dto); 
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        try {
            var res = await _api.DeletePartyTypeAsync(id);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


}