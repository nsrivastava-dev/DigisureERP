using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;        
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Services.MATERIAL.Activity;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.API.Controllers.MATERIAL.Activity;
[ApiController]
[Route("api/MATERIAL/Activity/Enquiry")]
[Authorize]
//[HasPermission("MANAGE_MATERIAL_ENQUIRY")]
public class EnquiryController : ControllerBase
{
    private readonly EnquiryService _service;
    public EnquiryController(EnquiryService service) => _service = service;


    #region Get Indents For Enquiry
    [HttpGet("GetIndentsForEnquiry")]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY", PermissionOp.View)]
    public async Task<IActionResult> GetIndentsForEnquiryAsync([FromQuery] bool ShowEnquiryGenerated = false)
    {
        return Ok(await _service.GetIndentsForEnquiryAsync(ShowEnquiryGenerated));
    }
    #endregion

    #region Get Indent Details For Enquiry
    [HttpGet("GetIndentDetailForEnquiry")]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY", PermissionOp.View)]
    public async Task<IActionResult> GetIndentDetailForEnquiryAsync(int DataPeriod,int IndentNo)
    {
        return Ok(await _service.GetIndentDetailForEnquiryAsync(DataPeriod, IndentNo));
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Material_CreateEnquiryDto dto)
    {

        var response = new CommonResponseForEnquiry();
        response = await _service.CreateAsync(dto);
        return Ok(response);

    }

    #endregion

    #region Get
    [HttpGet("GetAllEnquiry")]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY", PermissionOp.View)]
    public async Task<IActionResult> GetAll(int? DataPeriod)
    {
      var res = await _service.GetAllAsync(DataPeriod);
        return Ok(res);
    }
    #endregion

    #region GetEnquiredSuppliersAsync
    [HttpGet("GetEnquiredSuppliers")]
    //[RequiresPermission("MANAGE_MATERIAL_ENQUIRY", PermissionOp.View)]
    public async Task<IActionResult> GetEnquiredSuppliersAsync([FromQuery] int IndentNo, [FromQuery] int IndentDataPeriod)
    {
        return Ok(await _service.GetEnquiredSuppliersAsync(IndentNo, IndentDataPeriod));
    }

    #endregion
}