using DigisureERP.API.Authorization;
using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Application.Services.Sales.Master;
using DigisureERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.API.Controllers.Sales.Master;

[ApiController]
[Route("api/Sales/Master/Bank")]
//[HasPermission("MANAGE_SALES_BANK")]
[Authorize]
public class BankController : ControllerBase
{
    private readonly BankService _service;
    public BankController(BankService service) => _service = service;

    [HttpGet]
    //[RequiresPermission("MANAGE_SALES_BANK", PermissionOp.View)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    //[RequiresPermission("MANAGE_SALES_BANK", PermissionOp.View)]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    //[RequiresPermission("MANAGE_SALES_BANK", PermissionOp.Add)]
    public async Task<IActionResult> Create([FromBody] CreateBankDto dto)
    {
        var res = new CommonResponse();
         res = await _service.CreateAsync(dto);
        return Ok(res);
    }


    [HttpPost("{id}")]
    //[RequiresPermission("MANAGE_SALES_BANK", PermissionOp.Edit)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBankDto dto)
    {
        var res = new CommonResponse();
        res = await _service.UpdateAsync(id, dto);
        return Ok(res);
    }


    [HttpDelete("{id}")]
    //[RequiresPermission("MANAGE_SALES_BANK", PermissionOp.Delete)]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _service.DeleteAsync(id);
        return Ok(res);
    }


}