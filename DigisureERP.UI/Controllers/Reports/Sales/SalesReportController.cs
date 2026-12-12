using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Reports.Sales;
using DigisureERP.ReportRenderer;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Syncfusion.EJ2.Spreadsheet;
using System.Data;
using System.Net.Mime;

namespace DigisureERP.UI.Controllers.Reports.Sales
{
    [Authorize]
    [Module("Sales")]
    [Route("Sales/Reports/[action]")]
    public class SalesReportController : Controller
    {
        private readonly DigisureERPApiClient _api;
        private readonly IReportRenderer _reportRenderer;
        private readonly string _clientName;
        private readonly DefinationHelper _definationHelper;

        public SalesReportController(DigisureERPApiClient api, IReportRenderer reportRenderer, IConfiguration configuration, DefinationHelper definationHelper)
        {
            _api = api;
            _reportRenderer = reportRenderer;
            _clientName = configuration["CustomerName"] ?? string.Empty;
            _definationHelper = definationHelper;
        }

        public IActionResult SalesSIRRegisterReport()
        {
            return View("~/Views/Reports/Sales/SalesSIRRegisterReport.cshtml");
        }
        public IActionResult SalesAdviceReport()
        {
            return View("~/Views/Reports/Sales/SalesAdviceReport.cshtml");
        }
        public IActionResult PartyLedgerReport()
        {
            return View("~/Views/Reports/Sales/PartyLedgerReport.cshtml");
        }

        public IActionResult SalesSugarSaleAccountRegisterReport()
        {
            return View("~/Views/Reports/Sales/SalesSugarSaleAccountRegisterReport.cshtml");
        }
        public IActionResult SalesStockStatusReport()
        {
            return View("~/Views/Reports/Sales/SalesStockStatusReport.cshtml");
        }

        public IActionResult SalesSugarSaleRegisterReport()
        {
            return View("~/Views/Reports/Sales/SalesSugarSaleRegisterReport.cshtml");
        }

        public IActionResult SalesClosingSugarStockReport()
        {
            return View("~/Views/Reports/Sales/SalesClosingSugarStockReport.cshtml");
        }
        public IActionResult AgentWiseDespatchFreeSaleSugarReport()
        {
            return View("~/Views/Reports/Sales/AgentwiseDespatchFreeSaleSugarReport.cshtml");
        }
        public IActionResult ReleaseOrderSalesSummaryReport()
        {
            return View("~/Views/Reports/Sales/ReleaseOrderSalesSummaryReport.cshtml");
        }
        public IActionResult AgentSaleSummaryReport()
        {
            return View("~/Views/Reports/Sales/AgentSaleSummaryReport.cshtml");
        }
        
        public IActionResult ProductTypeSaleSummaryReport()
        {
            return View("~/Views/Reports/Sales/ProductTypeSaleSummaryReport.cshtml");
        }

        //public IActionResult SIRRegisterReport1()
        //{
        //    return View("~/Views/Reports/Sales/SIRRegisterReport1.cshtml");
        //}

        public IActionResult SaleOrderReport()
        {
            return View("~/Views/Reports/Sales/SaleOrderReport.cshtml");
        }

        public IActionResult DailyProductionReport()
        {
            return View("~/Views/Reports/Sales/DailyProductionReport.cshtml");
        }

        #region Report Type 

        #region Report Excel 

        [HttpPost]
        public async Task<IActionResult> ReportExcel([FromBody] SIRRegisterReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();
            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.SIRRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.SugarSaleAccountRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.StockStatusReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 4)
            {
                data = await _api.SugarSaleRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 5)
            {
                data = await _api.SalesAdviceReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 6)
            {
                data = await _api.PartyLedgerReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 7)
            {
                data = await _api.ClosingSugarStockReportAsync(dto) ?? [];
            }
             if (dto.ReportCode == 8)
            {
                data = await _api.AgentWiseDespatchFreeSaleSugarReportAsync(dto) ?? [];
            }
             
             if (dto.ReportCode == 9)
            {
                data = await _api.ReleaseOrderSalesSummaryReportAsync(dto) ?? [];
            }
                      
             if (dto.ReportCode == 10)
            {
                data = await _api.AgentSaleSummaryReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 11)
            {
                data = await _api.ProductTypeSaleSummaryReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 12)
            {
                data = await _api.SIRRegisterReportAsync1(dto) ?? [];
            }

            if (dto.ReportCode == 13)
            {
                data = await _api.SaleOrderReportAsync(dto) ?? [];
            }
              
            if (dto.ReportCode == 14)
            {
                data = await _api.DailyProductionReportAsync(dto) ?? [];
            }
              

            _ = Task.Run(() =>
            {
                try
                {
                    byte[] bytes;
                    string fileName;
                    string contentType;

                    switch (dto.ReportCode)
                    {
                        case 1:
                            {
                                var result = GenerateReport(
                                    (List<SIRRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 2:
                            {
                                var result = GenerateReport(
                                    (List<SugarSaleAccountRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 3:
                            {
                                var result = GenerateReport(
                                    (List<StockStatusReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 4:
                            {
                                var result = GenerateReport(
                                    (List<SugarSaleRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<SalesAdviceReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 6:
                            {
                                var result = GenerateReport(
                                    (List<SalesPartyLedgerBalanceResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 7:
                            {
                                var result = GenerateReport(
                                    (List<SalesClosingSugarStockResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<AgentwiseDespatchFreeSaleSugarReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 9:
                            {
                                var result = GenerateReport(
                                    (List<ReleaseOrderSalesSummaryReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 10:
                            {
                                var result = GenerateReport(
                                    (List<AgentSaleSummaryReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 11:
                            {
                                var result = GenerateReport(
                                    (List<ProductTypeSaleSummaryReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 12:
                            {
                                var result = GenerateReport(
                                    (List<SIRRegisterReportResponseDto1>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 13:
                            {
                                var result = GenerateReport(
                                    (List<SaleOrderReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);
                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 14:
                            {
                                var result = GenerateReport(
                                    (List<DailyProductionReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);
                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        default:
                            throw new Exception("Invalid Report Code.");
                    }

                    ReportProgressStore.Complete(
                        jobId,
                        bytes,
                        fileName,
                        contentType);
                }
                catch (Exception ex)
                {
                    ReportProgressStore.Fail(jobId, ex.Message);
                }
            });
            return Json(new { jobId });
        }

        #endregion

        #region Report PDF

        [HttpPost]
        public async Task<IActionResult> ReportPdf([FromBody] SIRRegisterReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.SIRRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.SugarSaleAccountRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.StockStatusReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 4)
            {
                data = await _api.SugarSaleRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 5)
            {
                data = await _api.SalesAdviceReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 6)
            {
                data = await _api.PartyLedgerReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 7)
            {
                data = await _api.ClosingSugarStockReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 8)
            {
                data = await _api.AgentWiseDespatchFreeSaleSugarReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 9)
            {
                data = await _api.ReleaseOrderSalesSummaryReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 10)
            {
                data = await _api.AgentSaleSummaryReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 11)
            {
                data = await _api.ProductTypeSaleSummaryReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 12)
            {
                data = await _api.SIRRegisterReportAsync1(dto) ?? [];
            }
            
            if (dto.ReportCode == 13)
            {
                data = await _api.SaleOrderReportAsync(dto) ?? [];
            }
            
            if (dto.ReportCode == 14)
            {
                data = await _api.DailyProductionReportAsync(dto) ?? [];
            }

            _ = Task.Run(() =>
            {
                try
                {
                    byte[] bytes;
                    string fileName;
                    string contentType;

                    switch (dto.ReportCode)
                    {
                        case 1:
                            {
                                var result = GenerateReport(
                                    (List<SIRRegisterReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 2:
                            {
                                var result = GenerateReport(
                                    (List<SugarSaleAccountRegisterReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 3:
                            {
                                var result = GenerateReport(
                                    (List<StockStatusReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 4:
                            {
                                var result = GenerateReport(
                                    (List<SugarSaleRegisterReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<SalesAdviceReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 6:
                            {
                                var result = GenerateReport(
                                    (List<SalesPartyLedgerBalanceResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 7:
                            {
                                var result = GenerateReport(
                                    (List<SalesClosingSugarStockResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<AgentwiseDespatchFreeSaleSugarReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 9:
                            {
                                var result = GenerateReport(
                                    (List<ReleaseOrderSalesSummaryReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 10:
                            {
                                var result = GenerateReport(
                                    (List<AgentSaleSummaryReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 11:
                            {
                                var result = GenerateReport(
                                    (List<ProductTypeSaleSummaryReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 12:
                            {
                                var result = GenerateReport(
                                    (List<SIRRegisterReportResponseDto1>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 13:
                            {
                                var result = GenerateReport(
                                    (List<SaleOrderReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);
                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 14:
                            {
                                var result = GenerateReport(
                                    (List<DailyProductionReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);
                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        default:
                            throw new Exception("Invalid Report Code.");
                    }

                    ReportProgressStore.Complete(
                        jobId,
                        bytes,
                        fileName,
                        contentType);
                }
                catch (Exception ex)
                {
                    ReportProgressStore.Fail(jobId, ex.Message);
                }
            });

            return Json(new { jobId });
        }

        #endregion

        #region Report Text

        [HttpPost]
        public async Task<IActionResult> ReportText([FromBody] SIRRegisterReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.SIRRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.SugarSaleAccountRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.StockStatusReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 4)
            {
                data = await _api.SugarSaleRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 5)
            {
                data = await _api.SalesAdviceReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 6)
            {
                data = await _api.PartyLedgerReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 7)
            {
                data = await _api.ClosingSugarStockReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 8)
            {
                data = await _api.AgentWiseDespatchFreeSaleSugarReportAsync(dto) ?? [];
            }
            
            if (dto.ReportCode == 9)
            {
                data = await _api.ReleaseOrderSalesSummaryReportAsync(dto) ?? [];
            }
            
            if (dto.ReportCode == 10)
            {
                data = await _api.AgentSaleSummaryReportAsync(dto) ?? [];
            }
            
            if (dto.ReportCode == 11)
            {
                data = await _api.ProductTypeSaleSummaryReportAsync(dto) ?? [];
            }
            
            if (dto.ReportCode == 12)
            {
                data = await _api.SIRRegisterReportAsync1(dto) ?? [];
            }
            
            if (dto.ReportCode == 13)
            {
                data = await _api.SaleOrderReportAsync(dto) ?? [];
            }
            
            if (dto.ReportCode == 14)
            {
                data = await _api.DailyProductionReportAsync(dto) ?? [];
            }

            _ = Task.Run(() =>
            {
                try
                {
                    byte[] bytes;
                    string fileName;
                    string contentType;

                    switch (dto.ReportCode)
                    {
                        case 1:
                            {
                                var result = GenerateReport(
                                    (List<SIRRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 2:
                            {
                                var result = GenerateReport(
                                    (List<SugarSaleAccountRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 3:
                            {
                                var result = GenerateReport(
                                    (List<StockStatusReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 4:
                            {
                                var result = GenerateReport(
                                    (List<SugarSaleRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<SalesAdviceReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 6:
                            {
                                var result = GenerateReport(
                                    (List<SalesPartyLedgerBalanceResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 7:
                            {
                                var result = GenerateReport(
                                    (List<SalesClosingSugarStockResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                             case 8:
                            {
                                var result = GenerateReport(
                                    (List<AgentwiseDespatchFreeSaleSugarReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                             case 9:
                            {
                                var result = GenerateReport(
                                    (List<ReleaseOrderSalesSummaryReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                             case 10:
                            {
                                var result = GenerateReport(
                                    (List<AgentSaleSummaryReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                             case 11:
                            {
                                var result = GenerateReport(
                                    (List<ProductTypeSaleSummaryReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                             case 12:
                            {
                                var result = GenerateReport(
                                    (List<SIRRegisterReportResponseDto1>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode, dto);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 13:
                            {
                                var result = GenerateReport(
                                    (List<SaleOrderReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);
                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 14:
                            {
                                var result = GenerateReport(
                                    (List<DailyProductionReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);
                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        default:
                            throw new Exception("Invalid Report Code.");
                    }

                    ReportProgressStore.Complete(
                        jobId,
                        bytes,
                        fileName,
                        contentType);
                }
                catch (Exception ex)
                {
                    ReportProgressStore.Fail(jobId, ex.Message);
                }
            });

            return Json(new { jobId });
        }

        #endregion

        #region Report HTML 

        [HttpPost]
        public async Task<IActionResult> ReportHTML([FromBody] SIRRegisterReportRequestDto dto)
        {

            object data = new();

            switch (dto.ReportCode)
            {
                case 1:
                    data = await _api.SIRRegisterReportAsync(dto) ?? [];
                    break;

                case 2:
                    data = await _api.SugarSaleAccountRegisterReportAsync(dto) ?? [];
                    break;

                case 3:
                    data = await _api.StockStatusReportAsync(dto) ?? [];
                    break;

                case 4:
                    data = await _api.SugarSaleRegisterReportAsync(dto) ?? [];
                    break;
                case 5:
                    data = await _api.SalesAdviceReportAsync(dto) ?? [];
                    break;
                case 6:
                    data = await _api.PartyLedgerReportAsync(dto) ?? [];
                    break;
                case 7:
                    data = await _api.ClosingSugarStockReportAsync(dto) ?? [];
                    break;
                case 8:
                    data = await _api.AgentWiseDespatchFreeSaleSugarReportAsync(dto) ?? [];
                    break;
                    
                case 9:
                    data = await _api.ReleaseOrderSalesSummaryReportAsync(dto) ?? [];
                    break;
                    
                case 10:
                    data = await _api.AgentSaleSummaryReportAsync(dto) ?? [];
                    break;
                    
                case 11:
                    data = await _api.ProductTypeSaleSummaryReportAsync(dto) ?? [];
                    break;

                //case 12:
                //    data = await _api.SIRRegisterReportAsync1(dto) ?? [];
                //    break;

                case 13:
                    data = await _api.SaleOrderReportAsync(dto) ?? [];
                    break;

                case 14:
                    data = await _api.DailyProductionReportAsync(dto) ?? [];
                    break;

                default:
                    throw new Exception("Invalid Report Code.");
            }

            var jobId = Guid.NewGuid().ToString();

            var result = dto.ReportCode switch
            {
                1 => GenerateReport(
                    (List<SIRRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),

                2 => GenerateReport(
                    (List<SugarSaleAccountRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),

                3 => GenerateReport(
                    (List<StockStatusReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),

                4 => GenerateReport(
                    (List<SugarSaleRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),
                5 => GenerateReport(
                    (List<SalesAdviceReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),
                6 => GenerateReport(
                    (List<SalesPartyLedgerBalanceResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),
                7 => GenerateReport(
                    (List<SalesClosingSugarStockResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode,dto),
                8 => GenerateReport(
                    (List<AgentwiseDespatchFreeSaleSugarReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode,dto),
                9 => GenerateReport(
                    (List<ReleaseOrderSalesSummaryReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode,dto),
                10 => GenerateReport(
                    (List<AgentSaleSummaryReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode,dto),
                11 => GenerateReport(
                    (List<ProductTypeSaleSummaryReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode,dto),

                //12 => GenerateReport(
                //    (List<SIRRegisterReportResponseDto1>)data,
                //    ReportFormat.Html,
                //    jobId, dto.ReportCode,dto),

               13 => GenerateReport(
               (List<SaleOrderReportResponseDto>)data,
               ReportFormat.Html,
               jobId, dto.ReportCode),

               14 => GenerateReport(
               (List<DailyProductionReportResponseDto>)data,
               ReportFormat.Html,
               jobId, dto.ReportCode),

                _ => throw new Exception("Invalid Report Code.")
            };

            return Content(
                System.Text.Encoding.UTF8.GetString(result.Bytes),
                "text/html");
        }

        #endregion

        #endregion

        #region Report Definition

        #region Generator Register
        private ReportResult GenerateReport<T>(List<T> data, ReportFormat format, string jobId,int? ReportCode, SIRRegisterReportRequestDto? dto = null)
        {
            ReportProgressStore.Update(
                jobId,
                10,
                "Preparing report...");
            ReportResult result;
            switch (ReportCode)
            {
                case 1:
                    {
                        var def = _definationHelper.BuildSIRRegisterReportDefinition();
                         result =
                _reportRenderer.Render<T>(
                    format: format,
                    data: data,
                    def: def,
                    dateRange: null,
                    fileName: $"SIRRegister_{DateTime.Now:yyyyMMddHHmmss}",
                    jobId: jobId);
                        break;
                    }

                case 2:
                    {
                        var def = _definationHelper.BuildSugarSaleAccountRegisterReportDefinition();
                         result =
                _reportRenderer.Render<T>(
                    format: format,
                    data: data,
                    def: def,
                    dateRange: null,
                    fileName: $"SugarSaleAccountRegister_{DateTime.Now:yyyyMMddHHmmss}",
                    jobId: jobId);
                        break;
                    }

                case 3:
                    {
                        var def = _definationHelper.BuildStockStatusReportDefinition();
                         result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"StockStatus_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 4:
                    {

                        var def = _definationHelper.BuildSugarSaleRegisterReportDefinition();
                         result =_reportRenderer.Render<T>(
                         format: format,
                         data: data,
                         def: def,
                         dateRange: null,
                         fileName: $"SugarSaleRegister_{DateTime.Now:yyyyMMddHHmmss}",
                         jobId: jobId);
                        break;
                    }

                case 5:
                    {

                        var def = _definationHelper.BuildSalesAdviceReportDefinition();
                         result =
              _reportRenderer.Render<T>(
                  format: format,
                  data: data,
                  def: def,
                  dateRange: null,
                  fileName: $"SalesAdviceRegister_{DateTime.Now:yyyyMMddHHmmss}",
                  jobId: jobId);
                        break;
                    }
                case 6:
                    {
                  var def = _definationHelper.BuildPartyLedgerReportDefinition();
                  result = _reportRenderer.Render<T>(
                  format: format,
                  data: data,
                  def: def,
                  dateRange: null,
                  fileName: $"PartyLedgerBalance_{DateTime.Now:yyyyMMddHHmmss}",
                  jobId: jobId);
                        break;
                    }
                

                case 7:
                    {
                        if (dto == null || string.IsNullOrWhiteSpace(dto.StockDate))
                        {
                            throw new ArgumentException(
                                "StockDate is required for Closing Sugar Stock report.");
                        }

                        DateTime stockDate = DateTime.ParseExact(
                            dto.StockDate,
                            "dd/MM/yyyy",
                            System.Globalization.CultureInfo.InvariantCulture);

                        string season = data
                            .OfType<SalesClosingSugarStockResponseDto>()
                            .Select(x => x.ST_SEASON)
                            .FirstOrDefault() ?? "";


                        // grade Wise calculation ---------- Start

                        var stockRows = data.OfType<SalesClosingSugarStockResponseDto>().ToList();
                        var gradeTotals = stockRows.GroupBy(x => x.PG_NAME).ToDictionary(g => g.Key, g => g.Sum(x => x.ClosingStock ?? 0m));

                        foreach (var row in stockRows)
                        {
                            row.GradeWiseTotal = gradeTotals.GetValueOrDefault(row.PG_NAME ?? "", 0m);
                        }

                        // grade Wise calculation ------------- End

                        var def = _definationHelper
                            .BuildSalesClosingSugarStockReportDefinition(stockDate, season);

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"SalesClosingSugarStock_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }
                case 8:
                    {
                        var def = _definationHelper.BuildAgentWiseDespatchFreeSaleSugarReportDefinition(dto.DateFrom,dto.DateTill);
                        result = _reportRenderer.Render<T>(
                        format: format,
                        data: data,
                        def: def,
                        dateRange: null,
                        fileName: $"AgentWiseDespatchFreeSaleSugar_{DateTime.Now:yyyyMMddHHmmss}",
                        jobId: jobId);
                        break;
                    }
                case 9:
                    {
                        var def = _definationHelper.BuildReleaseOrderSalesSummaryReportDefinition(dto.InvoiceDate);
                        result = _reportRenderer.Render<T>(
                        format: format,
                        data: data,
                        def: def,
                        dateRange: null,
                        fileName: $"ReleaseOrderSalesSummary_{DateTime.Now:yyyyMMddHHmmss}",
                        jobId: jobId);
                        break;
                    }
                  

                case 10:
                    {
                        var rows = data.OfType<AgentSaleSummaryReportResponseDto>().ToList();
                        string season = data.OfType<AgentSaleSummaryReportResponseDto>().Select(x => x.Season).FirstOrDefault() ?? "";

                        string product = rows.Select(x => x.Product).FirstOrDefault() ?? "";

                        var def = _definationHelper
                            .BuildAgentSaleSummaryReportDefinition(season,product);

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"AgentSaleSummary_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                case 11:
                    {
                        var def = _definationHelper.BuildProductTypeSaleSummaryReportDefinition();
                        var rows = data
                            .OfType<ProductTypeSaleSummaryReportResponseDto>()
                            .ToList();

                        foreach (var group in rows.GroupBy(x => x.PdName))
                        {
                            bool firstRow = true;

                            foreach (var row in group)
                            {
                                if (!firstRow)
                                {
                                    row.StSeason = "";
                                }

                                firstRow = false;
                            }
                        }

                        result = _reportRenderer.Render<T>(
                        format: format,
                        data: data,
                        def: def,
                        dateRange: null,
                        fileName: $"ProductTypeSaleSummary_{DateTime.Now:yyyyMMddHHmmss}",
                        jobId: jobId);
                        break;
                    }


                //case 12:
                //    {
                //        var def = _definationHelper.BuildSIRRegisterReportDefinition1();
                //        result = _reportRenderer.Render<T>(
                //        format: format,
                //        data: data,
                //        def: def,
                //        dateRange: null,
                //        fileName: $"SIRRegisterReport1_{DateTime.Now:yyyyMMddHHmmss}",
                //        jobId: jobId);
                //        break;
                //    }


                case 13:
                    {
                      var def = _definationHelper.BuildSaleOrderReportDefinition();
                      result =
                      _reportRenderer.Render<T>(
                      format: format,
                      data: data,
                      def: def,
                      dateRange: null,
                      fileName: $"SaleOrder_{DateTime.Now:yyyyMMddHHmmss}",
                      jobId: jobId);
                      break;
                    }

                case 14:
                    {
                      var def = _definationHelper.BuildDailyProductionReportDefinition();
                      result =
                      _reportRenderer.Render<T>(
                      format: format,
                      data: data,
                      def: def,
                      dateRange: null,
                      fileName: $"DailyProductionReport_{DateTime.Now:yyyyMMddHHmmss}",
                      jobId: jobId);
                      break;
                    }

                default:
                    throw new Exception("Invalid Report Code.");
            }

           

            ReportProgressStore.Update(
                jobId,
                50,
                "Generating report...");

           

            ReportProgressStore.Update(
                jobId,
                100,
                "Completed");

            return result;
        }

        #endregion

      
        #endregion
    }
}
