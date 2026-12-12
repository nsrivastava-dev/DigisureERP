using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Material.Master;

using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Material.Master;

[ApiController]
[Route("api/Material/Master/EnquiryPdfTerms")]
//[HasPermission("MANAGE_MATERIAL_ENQUIRY_PDFTERMS")]
[Authorize]
public class EnquiryPdfTermsController : ControllerBase
{
    private readonly EnquiryPdfTermsService _service;
    public EnquiryPdfTermsController(EnquiryPdfTermsService service) => _service = service;

    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY_PDFTERMS", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY_PDFTERMS", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY_PDFTERMS", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateEnquiryPdfTermsDto dto)
    {
        var res = new CommonResponse();
         res = await _service.CreateAsync(dto);
        return Ok(res);
    }


    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY_PDFTERMS", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEnquiryPdfTermsDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }


    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_MATERIAL_EENQUIRY_PDFTERMS", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        var res  = await _service.DeleteAsync(id);
        return Ok(res);
    }


}