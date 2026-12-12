using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/Voucher/[action]")]
public class VoucherController : Controller
{
    private readonly DigisureERPApiClient _api;
    public VoucherController(DigisureERPApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Voucher";
        return View("~/Views/Finance/Activities/Voucher/Index.cshtml");
    }
    #endregion

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetVoucherPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"Voucher_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetVoucherExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"Voucher_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion

    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetVouchersAsync();
        return Json(new { result = data, count = data.Count });
    }

    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(short dataPeriod, string type, int number)
    {
        try
        {
            var res = new VoucherDto();
            var response = await _api.GetByIdVoucherAsync(dataPeriod, type, number);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion


    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateVoucherDto dto)
    {
        try 
        { 
            return Ok(await _api.CreateVoucherAsync(dto));
        }
        catch (Exception ex)
        { 
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(short dataPeriod, string type, int number, [FromBody] UpdateVoucherDto dto)
    {
        try
        { 
            return Ok(await _api.UpdateVoucherAsync(dataPeriod, type, number, dto));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message }); 
        }
    }
    #endregion

    #region Delete
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short dataPeriod, string type, int number)
    {
        try
        { 
            return Ok(await _api.DeleteVoucherAsync(dataPeriod, type, number));
        }
        catch (Exception ex) 
        { 
            return BadRequest(new { error = ex.Message }); 
        }
    }
    #endregion
}

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/VoucherDetail/[action]")]
public class VoucherDetailController : Controller
{
    private readonly DigisureERPApiClient _api;
    public VoucherDetailController(DigisureERPApiClient api) => _api = api;

    #region Report pdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetVoucherDetailPdfAsync();
        return File(bytes, "application/pdf", $"VoucherDetail_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    #endregion

    #region Report Excel

    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetVoucherDetailExcelAsync();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"VoucherDetail_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }

    #endregion

    #region Get All
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetVoucherDetailsAsync();
        return Json(new { result = data, count = data.Count });
    }

    #endregion

    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(short dataPeriod, string type, int number, int srNo)
    {
        try
        {
            var res = new VoucherDetailDto();
            var response = await _api.GetByIdVoucherDetailAsync(dataPeriod, type, number, srNo);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

    #region Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateVoucherDetailDto dto)
    {
        try 
        {
            return Ok(await _api.CreateVoucherDetailAsync(dto));
        }
        catch (Exception ex) 
        { 
            return BadRequest(new { error = ex.Message }); 
        }
    }

    #endregion

    #region Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(short dataPeriod, string type, int number, int srNo, [FromBody] UpdateVoucherDetailDto dto)
    {
        try 
        { 
            return Ok(await _api.UpdateVoucherDetailAsync(dataPeriod, type, number, srNo, dto));
        }
        catch (Exception ex) 
        { 
            return BadRequest(new { error = ex.Message }); 
        }
    }
    #endregion

    #region Delete

    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(short dataPeriod, string type, int number, int srNo)
    {
        try
        { 
            return Ok(await _api.DeleteVoucherDetailAsync(dataPeriod, type, number, srNo)); 
        }
        catch (Exception ex)
        { 
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion
}
