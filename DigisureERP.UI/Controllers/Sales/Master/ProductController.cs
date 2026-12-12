using DigisureERP.Application.DTOs.Sales.Master;
using DigisureERP.Domain.Entities;

//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
//using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Sales.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//==============================UI@Controllers================================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Sales.Master;
[Authorize]
[Module("Sales")]
[Route("sales/master/Product/[action]")]
public class ProductController : Controller
{
    private readonly SalesApiClient _api;
    public ProductController(SalesApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Product";
        //return View();
        return View("~/Views/sales/master/Product/Index.cshtml");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetProductAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Sales_CreateProductDto dto)
    {
        try 
        {

            var res = new CommonResponse();
            res = await _api.CreateProductAsync(dto);
            return Ok(res);

        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion
            

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Update(byte id, [FromBody] Sales_UpdateProductDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            res = await _api.UpdateProductAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion



    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Delete(byte id)
    {
        try 
        {
            var res = await _api.DeleteProductAsync(id); 
            return Ok(res); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(byte id)
    {
        try
        {
            var item = await _api.GetProductDetailAsync(id);
            return item is null ? NotFound(new { error = "Product not found." }) : Ok(item);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion
}