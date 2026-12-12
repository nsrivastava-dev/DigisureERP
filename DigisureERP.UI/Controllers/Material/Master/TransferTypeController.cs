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
[Route("Material/Master/TransferType/[action]")]
public class TransferTypeController : Controller
{
    private readonly DigisureERPApiClient _api;
    public TransferTypeController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Transfer Type";
        return View("~/Views/Material/Master/MaterialTransferType/Index.cshtml");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetMaterialTransferTypeAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateTransferTypeDto dto)
    {
        try {
            var res = new CommonResponse();
            res = await _api.CreateMaterialTransferTypeAsync(dto);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateTransferTypeDto dto)
    {
        try {
            var res = new CommonResponse();
            res=  await _api.UpdateMaterialTransferTypeAsync(id, dto); 
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        try {
            var res = await _api.DeleteMaterialTransferTypeAsync(id);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new TransferTypeDto();
            res = await _api.GetMaterialTransferTypeByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

}