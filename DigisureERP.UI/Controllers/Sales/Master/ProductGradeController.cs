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
[Route("sales/master/ProductGrade/[action]")]
public class ProductGradeController : Controller
{
    private readonly SalesApiClient _api;
    public ProductGradeController(SalesApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Product Grade";
        //return View();
        return View("~/Views/sales/master/ProductGrade/Index.cshtml");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetProductGradeAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion            

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Sales_CreateProductGradeDto dto)
    {
        try 
        {

            var res = new CommonResponse();
            res = await _api.CreateProductGradeAsync(dto);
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

    public async Task<IActionResult> Update(string compositeKey, [FromBody] Sales_UpdateProductGradeDto dto)
    {
        try 
        {
            var parts = compositeKey.Split("~~");
            var pgCode = Convert.ToByte(parts[0]);
            var pgGrade = Convert.ToByte(parts[1]);
            var res = new CommonResponse();
            res = await _api.UpdateProductGradeAsync(pgCode, pgGrade, dto);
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
            var pgCode = Convert.ToByte(parts[0]);
            var pgGrade = Convert.ToByte(parts[1]);

            var res = await _api.DeleteProductGradeAsync(pgCode, pgGrade);
            return Ok(res);
        }
        catch (Exception ex) 
        { 
            return BadRequest(new{error = ex.Message});  
        }
    }
    #endregion


        
}