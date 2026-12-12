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
[Route("sales/master/Scrap/[action]")]
[AllowAnonymous]
public class ScrapController : Controller
{
    private readonly SalesApiClient _api;
    public ScrapController(SalesApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Scrap";
        //return View();
        return View("~/Views/sales/master/Scrap/Index.cshtml");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetScrapAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Sales_CreateScrapDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            res = await _api.CreateScrapAsync(dto);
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

    public async Task<IActionResult> Update(string id, [FromBody] Sales_UpdateScrapDto dto)
    {
        try 
        {
            var res = new CommonResponse();
            res = await _api.UpdateScrapAsync(id, dto);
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
            var res = await _api.DeleteScrapAsync(id); 
            return Ok(res); 
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message}); 
        }
    }
    #endregion        
}