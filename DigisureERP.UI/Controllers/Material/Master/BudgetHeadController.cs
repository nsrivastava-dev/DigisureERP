using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Material.Master;

[Authorize]
[Module("Material")]
[Route("Material/Master/BudgetHead/[action]")]
public class BudgetHeadController : Controller
{
    private readonly DigisureERPApiClient _api;
    public BudgetHeadController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Budget Head";
        return View("~/Views/Material/Master/MaterialBudgetHead/Index.cshtml");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetMaterialBudgetHeadAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateBudgetHeadDto dto)
    {
        try {
            var res = new CommonResponse();
            res = await _api.CreateMaterialBudgetHeadAsync(dto);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBudgetHeadDto dto)
    {
        try {
            var res = new CommonResponse();
            res=  await _api.UpdateMaterialBudgetHeadAsync(id, dto); 
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try {
            var res = await _api.DeleteMaterialBudgetHeadAsync(id);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var res = new BudgetHeadDto();
            res = await _api.GetMaterialBudgetHeadByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion

}