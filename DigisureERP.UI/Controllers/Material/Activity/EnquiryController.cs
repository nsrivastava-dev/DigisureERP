using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Material.Master;
using DigisureERP.Application.DTOs.MATERIAL.Activity;
using DigisureERP.Application.Services.MATERIAL.Activity;
using DigisureERP.Domain.Entities;
//using DigisureERP.UI.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Material.Master;

//using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using static System.Net.WebRequestMethods;
//==============================UI@Controllers================================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
namespace DigisureERP.UI.Controllers.MATERIAL.Activity;
[Authorize]
[Module("Material")]
[Route("MATERIAL/Activity/enquiry/[action]")]
public class EnquiryController : Controller
{
    private readonly MaterialApiClient _api;
    public EnquiryController(MaterialApiClient api) => _api = api;

    #region Craete Enquiry Index
    public IActionResult CreateEnquiryIndex()
    {
        ViewData["Title"] = "Create Enquiry";
        //return View();
        return View("~/Views/MATERIAL/Activity/Enquiry/CreateEnquiryIndex.cshtml");
    }

    [HttpGet]
    public async Task<IActionResult> GetIndentsForEnquiry([FromQuery] bool ShowEnquiryGenerated = false)
    {
        var result = await _api.GetIndentsForEnquiryAsync(ShowEnquiryGenerated);
        return Json(new { result });    
    }

    [HttpGet]
    public async Task<IActionResult> GetIndentDetailForEnquiry(int DataPeriod,int IndentNo)
    {
   
        var data = await _api.GetIndentDetailForEnquiryAsync(DataPeriod, IndentNo);
        return Json(new { result = data, count = data.Count });
    }


    #endregion

    #region Create
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Material_CreateEnquiryDto dto)
    {
        try
        {
            var parameters = new Material_CreateEnquiryDto
            {
                IndentDataPeriod = dto.IndentDataPeriod,
                EnquiryDataPeriod = HttpContext.Session.GetInt32("FinancialYearID"),
                IndentNo = dto.IndentNo,
                Suppliers = dto.Suppliers,
            };
            var res = new CommonResponseForEnquiry();
            res = await _api.CreateEnquiryAsync(parameters);
            return Ok(res);

        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
    #endregion

    #region Enquiry Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Enquiry";
        //return View();
        return View("~/Views/MATERIAL/Activity/Enquiry/Index.cshtml");
    }
    #endregion


    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAllEnquiry()
    {
        var dataPeriod = HttpContext.Session.GetInt32("FinancialYearID");
        var data = await _api.GetEnquiryAsync(dataPeriod);
        return Json(new { result = data, count = data.Count });
    }
    #endregion

    #region GetEnquiredSuppliers
    [HttpGet]
    public async Task<IActionResult> GetEnquiredSuppliers(int IndentNo, int IndentDataPeriod)
    {
        var result = await _api.GetEnquiredSuppliersAsync(IndentNo, IndentDataPeriod);
        return Json(new { result });
    }
    #endregion
}