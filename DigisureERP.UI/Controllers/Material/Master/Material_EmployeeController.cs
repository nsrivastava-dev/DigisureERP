using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Material.Master;

[Authorize]
[Module("Material")]
[Route("Material/Master/Employee/[action]")]
public class Material_EmployeeController : Controller
{
    private readonly DigisureERPApiClient _api;
    public Material_EmployeeController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "Account Group";
        return View("~/Views/Material/Master/Employee/Index.cshtml");
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetMaterialEmployeeAsync();
        return Json(new { result = data, count = data.Count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] Material_CreateEmployeeDto dto)
    {
        try {
            var res = new CommonResponse();
            res = await _api.CreateMaterialEmployeeAsync(dto);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string id, [FromBody] Material_UpdateEmployeeDto dto)
    {
        try {
            var res = new CommonResponse();
            res=  await _api.UpdateMaterialEmployeeAsync(id, dto); 
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        try {
            var res = await _api.DeleteMaterialEmployeeAsync(id);
            return Ok(res); 
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }



    #region GetById

    [HttpGet]
    public async Task<IActionResult> GetById(string id)
    {
        try
        {
            var res = new Material_EmployeeDto();
            res = await _api.GetEmployeeByIdAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion


}