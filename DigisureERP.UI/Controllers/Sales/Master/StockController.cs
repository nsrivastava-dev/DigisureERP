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
[Route("sales/master/Stock/[action]")]
public class StockController : Controller
{
    private readonly SalesApiClient _api;
    public StockController(SalesApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Stock";
        //return View();
        return View("~/Views/sales/master/Stock/Index.cshtml");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetStockAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Sales_CreateStockDto dto)
    {
        try 
        {

            var res = new CommonResponse();
            res = await _api.CreateStockAsync(dto);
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

    public async Task<IActionResult> Update(string compositeKey, [FromBody] Sales_UpdateStockDto dto)
    {
        try 
        {
            var parts = compositeKey.Split("~~");
            var stType = parts[0];
            var stProduct = Convert.ToByte(parts[1]);
            var stGrade = Convert.ToByte(parts[2]);
            var res = new CommonResponse();
            res = await _api.UpdateStockAsync(stType, stProduct, stGrade, dto);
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
            var stType = parts[0];
            var stProduct = Convert.ToByte(parts[1]);
            var stGrade = Convert.ToByte(parts[2]);
            var res = await _api.DeleteStockAsync(stType, stProduct, stGrade);
            return Ok(res);
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message});  
        }
    }
    #endregion


        
}