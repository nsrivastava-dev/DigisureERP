using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using DigisureERP.UI.Services.Material.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Controllers.MATERIAL.Activity;

[Authorize]
[Module("Material")]
[Route("Material/Activity/Quotation")]
public class QuotationController : Controller
{
    private readonly MaterialApiClient _api;
    private readonly DigisureERPApiClient _baseApi;

    public QuotationController(MaterialApiClient api, DigisureERPApiClient baseApi)
    {
        _api     = api;
        _baseApi = baseApi;
    }

    private async Task<short> GetMaterialDataPeriodAsync()
    {
        var fyId   = HttpContext.Session.GetInt32("FinancialYearID") ?? 0;
        var fyList = await _baseApi.GetFinancialYearListAsync();
        return (short)(fyList?.FirstOrDefault(f => f.FinancialYearID == fyId)?.Material ?? 0);
    }

    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index()
    {
        ViewBag.MaterialDataPeriod = await GetMaterialDataPeriodAsync();
        return View("~/Views/MATERIAL/Activity/Quotation/Index.cshtml");
    }

    [HttpPost("GetList")]
    public async Task<IActionResult> GetList([FromBody] QuotationFilterDto filter)
    {
        var data = await _api.QuotationGetListAsync(filter);
        return Json(data);
    }

    [HttpGet("Entry")]
    public async Task<IActionResult> Entry(short? dataPeriod, string? suppCode, string? quotNo)
    {
        ViewBag.MaterialDataPeriod = await GetMaterialDataPeriodAsync();
        ViewBag.IsEdit      = dataPeriod.HasValue && !string.IsNullOrEmpty(suppCode) && !string.IsNullOrEmpty(quotNo);
        ViewBag.EditDataPeriod = dataPeriod;
        ViewBag.EditSuppCode   = suppCode;
        ViewBag.EditQuotNo     = quotNo;
        return View("~/Views/MATERIAL/Activity/Quotation/Entry.cshtml");
    }

    [HttpGet("GetQuotation")]
    public async Task<IActionResult> GetQuotation([FromQuery] short dataPeriod, [FromQuery] string suppCode, [FromQuery] string quotNo)
    {
        var dto = await _api.QuotationGetAsync(dataPeriod, suppCode, quotNo);
        return Json(dto);
    }

    [HttpPost("Save")]
    public async Task<IActionResult> Save([FromBody] QuotationSaveDto dto)
    {
        try
        {
            await _api.QuotationSaveAsync(dto);
            return Ok(new { success = true });
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] QuotationSaveDto dto)
    {
        try
        {
            await _api.QuotationUpdateAsync(dto);
            return Ok(new { success = true });
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromQuery] short dataPeriod, [FromQuery] string suppCode, [FromQuery] string quotNo)
    {
        try
        {
            await _api.QuotationDeleteAsync(dataPeriod, suppCode, quotNo);
            return Ok(new { success = true });
        }
        catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
    }
}
