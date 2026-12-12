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
[Route("sales/master/ValidRoAo/[action]")]
public class ValidRoAoController : Controller
{
    private readonly SalesApiClient _api;
    public ValidRoAoController(SalesApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Valid Release Order/ Allotment Order";
        //return View();
        return View("~/Views/sales/master/ValidRoAo/Index.cshtml");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetValidRoAoAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Sales_CreateValidRoAoDto dto)
    {
        try 
        {

            var res = new CommonResponse();
            res = await _api.CreateValidRoAoAsync(dto);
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

    public async Task<IActionResult> Update(string id, [FromBody] Sales_UpdateValidRoAoDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            res = await _api.UpdateValidRoAoAsync(id, dto);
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

    public async Task<IActionResult> Delete(string id)
    {
        try 
        {
            var res = await _api.DeleteValidRoAoAsync(id); 
            return Ok(res); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion


        
}