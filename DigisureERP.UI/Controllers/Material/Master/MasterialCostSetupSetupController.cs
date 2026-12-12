using DigisureERP.Domain.Entities;
using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Material.Master;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Material;

[Route("MasterialCostSetupSetup/[action]")]
public class MasterialCostSetupSetupController : Controller
{
    public IActionResult Index() => View("~/Views/Material/Master/MaterialCostSetupSetup/Index.cshtml");
}


[Route("MasterialCostSetupSetup/Department/[action]")]
public class DepartmentAjaxController : Controller
{
    private readonly MaterialApiClient _api;
    public DepartmentAjaxController(MaterialApiClient api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Json(await _api.GetDepartmentListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
             res = await _api.CreateDepartmentAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }

    }
       

    [HttpPost]
    public async Task<IActionResult> Update(string id, [FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateDepartmentAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }

    }

    [HttpDelete]
    public async Task<IActionResult> Delete(string id)
    {

        try
        {
            var res = await _api.DeleteDepartmentAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    

}


[Route("MasterialCostSetupSetup/Sections/[action]")]
public class SectionsAjaxController : Controller
{
    private readonly MaterialApiClient _api;
    public SectionsAjaxController(MaterialApiClient api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Json(await _api.GetSectionListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateSectionAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }

    }


    [HttpPost]
    public async Task<IActionResult> Update(string id, [FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateSectionAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var res = await _api.DeleteSectionAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

}


[Route("MasterialCostSetupSetup/Station/[action]")]
public class StationAjaxController : Controller
{
    private readonly MaterialApiClient _api;
    public StationAjaxController(MaterialApiClient api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> GetAll()
         => Json(await _api.GetStationListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateStationAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }

    }


    [HttpPost]
    public async Task<IActionResult> Update(string id, [FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateStationAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var res =  await _api.DeleteStationAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }


}


[Route("MasterialCostSetupSetup/CCentre/[action]")]
public class CCentreAjaxController : Controller
{
    private readonly MaterialApiClient _api;
    public CCentreAjaxController(MaterialApiClient api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Json(await _api.GetCCentreListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateCCentreAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }

    }


    [HttpPost]
    public async Task<IActionResult> Update(string id, [FromBody] object dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateCCentreAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var res = await _api.DeleteCCentreAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

}

