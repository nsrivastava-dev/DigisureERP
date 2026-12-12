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
[Route("Material/Master/EnquiryPdfTerms/[action]")]
public class EnquiryPdfTermsController : Controller
{
    private readonly DigisureERPApiClient _api;
    public EnquiryPdfTermsController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Account Group";
        return View("~/Views/Material/Master/EnquiryPdfTerms/Index.cshtml");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetEnquiryPdfTermsAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateEnquiryPdfTermsDto dto)
    {
        try {
            var res = new CommonResponse();
            res = await _api.CreateEnquiryPdfTermsAsync(dto);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEnquiryPdfTermsDto dto)
    {
        try {
            var res = new CommonResponse();
            res=  await _api.UpdateEnquiryPdfTermsAsync(id, dto); 
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try {
            var res = await _api.DeleteEnquiryPdfTermsAsync(id);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpGet]

    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var res = new EnquiryPdfTermsDto();
            res = await _api.GetEnquiryPdfTermsByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


}