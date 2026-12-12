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
[Route("sales/master/ProductAccounts/[action]")]
public class ProductAccountsController : Controller
{
    private readonly SalesApiClient _api;
    public ProductAccountsController(SalesApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Product Accounts";
        //return View();
        return View("~/Views/sales/master/ProductAccounts/Index.cshtml");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetProductAccountsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Sales_CreateProductAccountsDto dto)
    {
        try 
        {

            var res = new CommonResponse();
            res = await _api.CreateProductAccountsAsync(dto);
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

    public async Task<IActionResult> Update(string compositeKey, [FromBody] Sales_UpdateProductAccountsDto dto)
    {
        try 
        {
            var parts = compositeKey.Split("~~");
            var paType = Convert.ToByte(parts[0]);
            var paSaleType = Convert.ToByte(parts[1]);
            var paFree = Convert.ToBoolean(parts[2]);
            var paSeason = parts[3];
            var res = new CommonResponse();
            res = await _api.UpdateProductAccountsAsync(paType, paSaleType, paFree, paSeason, dto);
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

    public async Task<IActionResult> Delete(string compositeKey)
    {
        try 
        {
            var parts = compositeKey.Split("~~");
            var paType = Convert.ToByte(parts[0]);
            var paSaleType = Convert.ToByte(parts[1]);
            var paFree = Convert.ToBoolean(parts[2]);
            var paSeason = parts[3];
            var res = await _api.DeleteProductAccountsAsync(paType, paSaleType, paFree, paSeason);
            return Ok(res);
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message});  
        }
    }
    #endregion


        
}