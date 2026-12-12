using DigisureERP.Application.DTOs.Finance.Master;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.Finance.Master;

// == Added By Jaya on 08.07.2026 BSPL Heads
[Authorize]
[Module("Finance")]
[Route("Finance/Master/BsplHeads/[action]")]
public class BsplHeadController : Controller
{
    private readonly DigisureERPApiClient _api;
    public BsplHeadController(DigisureERPApiClient api) => _api = api;

    public IActionResult Index()
    {
        ViewData["Title"] = "BSPL Heads";
        return View("~/Views/Finance/Master/BsplHeads/Index.cshtml");
    }

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetBsplHeadsPdfAsync();
        return File(bytes, "application/pdf", $"BsplHeads_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetBsplHeadsExcelAsync();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BsplHeads_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region Get All
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetBsplHeadsAsync();
        return Json(new { result = data, count = data.Count });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(decimal id)
    {
        try
        {
            var res = new BsplHeadDto();
            var response = await _api.GetByIdBsplHeadAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion


    #region GetLookUp
    [HttpGet]
    public async Task<IActionResult> GetLookup()
    {
        var data = await _api.GetBsplHeadsLookupAsync();
        return Json(data);
    }

    #endregion

    #region Create

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateBsplHeadDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.CreateBsplHeadAsync(dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    #endregion

    #region Update

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(decimal id, [FromBody] UpdateBsplHeadDto dto)
    {
        try
        {
            var res = new CommonResponse();
            res = await _api.UpdateBsplHeadAsync(id, dto);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    
    }

    #endregion

    #region Delete

    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(decimal id)
    {
        try
        {
            var res = await _api.DeleteBsplHeadAsync(id);
            return Ok(res);
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
    #endregion
}
