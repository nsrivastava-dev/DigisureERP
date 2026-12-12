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
[Route("Material/Master/EnquiryConfiguration/[action]")]
public class EnquiryConfigurationController : Controller
{
    private readonly DigisureERPApiClient _api;
    public EnquiryConfigurationController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Account Group";
        return View("~/Views/Material/Master/EnquiryConfiguration/Index.cshtml");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetEnquiryConfigurationAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateEnquiryConfigurationDto dto)
    {
        try {
            var res = new CommonResponse();
            res = await _api.CreateEnquiryConfigurationAsync(dto);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEnquiryConfigurationDto dto)
    {
        try {
            var res = new CommonResponse();
            res=  await _api.UpdateEnquiryConfigurationAsync(id, dto); 
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try {
            var res = await _api.DeleteEnquiryConfigurationAsync(id);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpGet]

    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var res = new EnquiryConfigurationDto();
            res = await _api.GetEnquiryConfigurationByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


}