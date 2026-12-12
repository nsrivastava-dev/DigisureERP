using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.Services.Sales.Master;
using DigisureERP.Domain.Constants;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================API@Controllers===============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.API.Controllers.Sales.Master;
[ApiController]
[Route("api/sales/master/productgrade")]
//[HasPermission("MANAGE_SALES_PRODUCT_GRADE")]
[Authorize]
public class ProductGradeController : ControllerBase
{
    private readonly ProductGradeService _service;
    public ProductGradeController(ProductGradeService service) => _service = service;

    #region Get
    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_GRADE", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    #endregion

    #region GetById
    [HttpGet("{pgCode}/{pgGrade}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_GRADE", PermissionOp.View)]
    public async Task<IActionResult> GetById(byte pgCode, byte pgGrade)
    {
        var item = await _service.GetByIdAsync(pgCode, pgGrade);
        return item is null ? NotFound() : Ok(item);
    }
    #endregion

    #region Create

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_GRADE", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] Sales_CreateProductGradeDto dto)
    {

        var res = new CommonResponse();
        res = await _service.CreateAsync(dto);
        return Ok(res);

    }

    #endregion


    #region Update
    [HttpPost("{pgCode}/{pgGrade}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_GRADE", PermissionOp.Edit)]
    public async Task<IActionResult> Update(byte pgCode, byte pgGrade, [FromBody] Sales_UpdateProductGradeDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(pgCode, pgGrade, dto);
        return Ok(res);
    }
    #endregion



    #region Delete
    [HttpDelete("{pgCode}/{pgGrade}")]
    //[RequiresPermission("MANAGE_SALES_PRODUCT_GRADE", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(byte pgCode, byte pgGrade)
    {
        var res = await _service.DeleteAsync(pgCode, pgGrade);
        return Ok(res);
    }
    #endregion




}