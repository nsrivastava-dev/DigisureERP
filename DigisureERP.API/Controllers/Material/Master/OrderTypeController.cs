using DigisureERP.API.Authorization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.Services.Material.Master;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
namespace DigisureERP.API.Controllers.Material.Master;

[ApiController]
[Route("api/material/master/ordertype")]
[Authorize]
//[HasPermission("MANAGE_MATERIAL_ORDER_TYPE")]
public class OrderTypeController : ControllerBase
{
    private readonly OrderTypeService _service;
    public OrderTypeController(OrderTypeService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_MATERIAL_ORDER_TYPE", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    



}