
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Sales.Master;

[Authorize]
[Module("Sales")]
[Route("Sales/Master/Bank/[action]")]
public class BankController : Controller
{
    private readonly DigisureERPApiClient _api;
    public BankController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Bank";
        return View("~/Views/Sales/Master/Bank/Index.cshtml");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetBankAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateBankDto dto)
    {
        try {
            var res = new CommonResponse();
            res = await _api.CreateBankAsync(dto);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBankDto dto)
    {
        try {
            var res = new CommonResponse();
            res=  await _api.UpdateBankAsync(id, dto); 
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try {
            var res = await _api.DeleteBankAsync(id);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


}