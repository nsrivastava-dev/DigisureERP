using DigisureERP.Application.DTOs.Reports.Material;
using DigisureERP.Domain.Entities;
using DigisureERP.ReportRenderer;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Reports.Material;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace DigisureERP.UI.Controllers.Reports.Material
{
    [Authorize]
    [Module("Material")]
    [Route("Material/Reports/[action]")]
    public class MaterialReportController : Controller
    {


        #region Initialization 
        private readonly DigisureERPApiClient _api;
        private readonly IReportRenderer _reportRenderer;
        private readonly DefinationHelper _definationHelper;
        private readonly string _clientName;

        public MaterialReportController(DigisureERPApiClient api, IReportRenderer reportRenderer, IConfiguration configuration, DefinationHelper definationHelper)
        {
            _api = api;
            _reportRenderer = reportRenderer;
            _clientName = configuration["CustomerName"] ?? string.Empty;
            _definationHelper = definationHelper;
        }
        #endregion



        #region UI Rendering

        public IActionResult MaterialPurchaseOrderDetailsReport()
        {

            return View("~/Views/Reports/Material/MaterialPODetailReport.cshtml");
        }

        public IActionResult MaterialPurchaseOrderLOIReport()
        {

            return View("~/Views/Reports/Material/MaterialPOLOIReport.cshtml");
        }

        public IActionResult MaterialContractorChargeableReport()
        {
            return View("~/Views/Reports/Material/MaterialContractorChargeableReport.cshtml");
        }


        public IActionResult MaterialIndentReport()
        {
            return View("~/Views/Reports/Material/MaterialIndentReport.cshtml");
        }


        public IActionResult MaterialNRGP_RGPReport()
        {
            return View("~/Views/Reports/Material/MaterialNRGP_RGPReport.cshtml");
        }


        public IActionResult MaterialPendingPOReport()
        {
            return View("~/Views/Reports/Material/MaterialPendingPOReport.cshtml");
        }

        public IActionResult MaterialPendingPRReport()
        {
            return View("~/Views/Reports/Material/MaterialPendingPRReport.cshtml");
        }
        public IActionResult MaterialReceiptRegsiterReport()
        { 
            return View("~/Views/Reports/Material/MaterialReceiptRegsiterReport.cshtml");
        }

        public IActionResult MaterialStockInventoryReport()
        {
            return View("~/Views/Reports/Material/MaterialStockInventoryReport.cshtml");
        }

        public IActionResult MaterialStockLedgerSummaryReport()
        {
            return View("~/Views/Reports/Material/MaterialStockLedgerSummaryReport.cshtml");
        }

        public IActionResult MaterialPurchaseOrderRegisterReport()
        {
            return View("~/Views/Reports/Material/MaterialPORegisterReport.cshtml");
        }

        public async Task<IActionResult> MaterialQuotationComparativeReport()
        {
            var fyId = HttpContext.Session.GetInt32("FinancialYearID") ?? 0;
            var fyList = await _api.GetFinancialYearListAsync();
            var materialDataPeriod = fyList?.FirstOrDefault(f => f.FinancialYearID == fyId)?.Material ?? 0;
            ViewBag.MaterialDataPeriod = materialDataPeriod;
            return View("~/Views/Reports/Material/MaterialQuotationComparativeReport.cshtml");
        }

        public IActionResult MaterialStockPositionReport()
        {
            return View("~/Views/Reports/Material/MaterialStockPositionReport.cshtml");
        }

        #endregion


        #region Report Type

        #region Excel Report
        [HttpPost]
        public async Task<IActionResult> ReportExcel([FromBody] PurchaseOrderDetailsReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();
            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.PurchaseOrderDetailsReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.PurchaseOrderLOIReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.ContractorChargeableReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 4)
            {
                data = await _api.IndentReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 5)
            {
                data = await _api.NRGP_RGPReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 6)
            {
                data = await _api.PendingPOReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 7)
            {
                data = await _api.PendingPRReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 8)
            {
                data = await _api.ReceiptRegisterReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 9)
            {
                data = await _api.StockInventoryReportAsync() ?? [];
            }

            if (dto.ReportCode == 10)
            {
                data = await _api.StockLedgerSummaryReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 11)
            {
                data = await _api.PurchaseOrderRegisterReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 12)
            {
                var req12 = new StockPositionReportRequestDto { DateFrom = dto.DateFrom, DateTill = dto.DateTill };
                data = await _api.StockPositionReportAsync(req12) ?? [];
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
                                    (List<PurchaseOrderDetailsReportResponseDto>)data,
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
                                    (List<PurchaseOrderLOIReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 3:
                            {
                                var result = GenerateReport(
                                    (List<ContractorChargeableReportResponseDto>)data,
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
                                    (List<IndentReportResponseDto>)data,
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
                                    (List<NRGP_RGPReportResponseDto>)data,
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
                                    (List<PendingPOReportResponseDto>)data,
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
                                    (List<PendingPRReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<ReceiptRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 9:
                            {
                                var result = GenerateReport(
                                    (List<StockInventoryReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 10:
                            {
                                var result = GenerateReport(
                                    (List<StockLedgerSummaryReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 11:
                            {
                                var result = GenerateReport(
                                    (List<PurchaseOrderRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 12:
                            {
                                var result = GenerateReport(
                                    (List<StockPositionReportRowDto>)data,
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

        #region Pdf Report
        [HttpPost]
        public async Task<IActionResult> ReportPdf([FromBody] PurchaseOrderDetailsReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.PurchaseOrderDetailsReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.PurchaseOrderLOIReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 3)
            {
                data = await _api.ContractorChargeableReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 4)
            {
                data = await _api.IndentReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 5)
            {
                data = await _api.NRGP_RGPReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 6)
            {
                data = await _api.PendingPOReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 7)
            {
                data = await _api.PendingPRReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 8)
            {
                data = await _api.ReceiptRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 9)
            {
                data = await _api.StockInventoryReportAsync() ?? [];
            }

            if (dto.ReportCode == 10)
            {
                data = await _api.StockLedgerSummaryReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 11)
            {
                data = await _api.PurchaseOrderRegisterReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 12)
            {
                var req12 = new StockPositionReportRequestDto { DateFrom = dto.DateFrom, DateTill = dto.DateTill };
                data = await _api.StockPositionReportAsync(req12) ?? [];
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
                                    (List<PurchaseOrderDetailsReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 2:
                            {
                                var result = GenerateReport(
                                    (List<PurchaseOrderLOIReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 3:
                            {
                                var result = GenerateReport(
                                    (List<ContractorChargeableReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }


                        case 4:
                            {
                                var result = GenerateReport(
                                    (List<IndentReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<NRGP_RGPReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 6:
                            {
                                var result = GenerateReport(
                                    (List<PendingPOReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 7:
                            {
                                var result = GenerateReport(
                                    (List<PendingPRReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<ReceiptRegisterReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 9:
                            {
                                var result = GenerateReport(
                                    (List<StockInventoryReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 10:
                            {
                                var result = GenerateReport(
                                    (List<StockLedgerSummaryReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 11:
                            {
                                var result = GenerateReport(
                                    (List<PurchaseOrderRegisterReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 12:
                            {
                                var result = GenerateReport(
                                    (List<StockPositionReportRowDto>)data,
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

        #region Text Report
        [HttpPost]
        public async Task<IActionResult> ReportText([FromBody] PurchaseOrderDetailsReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.PurchaseOrderDetailsReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.PurchaseOrderLOIReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 3)
            {
                data = await _api.ContractorChargeableReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 4)
            {
                data = await _api.IndentReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 5)
            {
                data = await _api.NRGP_RGPReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 6)
            {
                data = await _api.PendingPOReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 7)
            {
                data = await _api.PendingPRReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 8)
            {
                data = await _api.ReceiptRegisterReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 9)
            {
                data = await _api.StockInventoryReportAsync() ?? [];
            }

            if (dto.ReportCode == 10)
            {
                data = await _api.StockLedgerSummaryReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 11)
            {
                data = await _api.PurchaseOrderRegisterReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 12)
            {
                var req12 = new StockPositionReportRequestDto { DateFrom = dto.DateFrom, DateTill = dto.DateTill };
                data = await _api.StockPositionReportAsync(req12) ?? [];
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
                                    (List<PurchaseOrderDetailsReportResponseDto>)data,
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
                                    (List<PurchaseOrderLOIReportResponseDto>)data,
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
                                    (List<ContractorChargeableReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }


                        case 4:
                            {
                                var result = GenerateReport(
                                    (List<IndentReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<NRGP_RGPReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 6:
                            {
                                var result = GenerateReport(
                                    (List<PendingPOReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 7:
                            {
                                var result = GenerateReport(
                                    (List<PendingPRReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<ReceiptRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 9:
                            {
                                var result = GenerateReport(
                                    (List<StockInventoryReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 10:
                            {
                                var result = GenerateReport(
                                    (List<StockLedgerSummaryReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 11:
                            {
                                var result = GenerateReport(
                                    (List<PurchaseOrderRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 12:
                            {
                                var result = GenerateReport(
                                    (List<StockPositionReportRowDto>)data,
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

        #region HTML Report
      
        [HttpPost]
        public async Task<IActionResult> ReportHTML([FromBody] PurchaseOrderDetailsReportRequestDto dto)
        {
            object data = new();

            switch (dto.ReportCode)
            {
                case 1:
                    data = await _api.PurchaseOrderDetailsReportAsync(dto) ?? [];
                    break;

                case 2:
                    data = await _api.PurchaseOrderLOIReportAsync(dto) ?? [];
                    break;

                case 3:
                    data = await _api.ContractorChargeableReportAsync(dto) ?? [];
                    break;

                case 4:
                    data = await _api.IndentReportAsync(dto) ?? [];
                    break;

                case 5:
                    data = await _api.NRGP_RGPReportAsync(dto) ?? [];
                    break;

                case 6:
                    data = await _api.PendingPOReportAsync(dto) ?? [];
                    break;

                case 7:
                    data = await _api.PendingPRReportAsync(dto) ?? [];
                    break;

                case 8:
                    data = await _api.ReceiptRegisterReportAsync(dto) ?? [];
                    break;

                case 9:
                    data = await _api.StockInventoryReportAsync() ?? [];
                    break;

                case 10:
                    data = await _api.StockLedgerSummaryReportAsync(dto) ?? [];
                    break;

                case 11:
                    data = await _api.PurchaseOrderRegisterReportAsync(dto) ?? [];
                    break;

                case 12:
                {
                    var req12 = new StockPositionReportRequestDto { DateFrom = dto.DateFrom, DateTill = dto.DateTill };
                    data = await _api.StockPositionReportAsync(req12) ?? [];
                    break;
                }

                default:
                    throw new Exception("Invalid Report Code.");
            }

            var jobId = Guid.NewGuid().ToString();

            var result = dto.ReportCode switch
            {
                1 => GenerateReport(
                    (List<PurchaseOrderDetailsReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),

                2 => GenerateReport(
                    (List<PurchaseOrderLOIReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),
                3 => GenerateReport(
                    (List<ContractorChargeableReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),

                4 => GenerateReport(
                (List<IndentReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                5 => GenerateReport(
                (List<NRGP_RGPReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                6 => GenerateReport(
                (List<PendingPOReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                7 => GenerateReport(
                (List<PendingPRReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                8 => GenerateReport(
                (List<ReceiptRegisterReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                9 => GenerateReport(
                (List<StockInventoryReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                10 => GenerateReport(
                (List<StockLedgerSummaryReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                11 => GenerateReport(
                (List<PurchaseOrderRegisterReportResponseDto>)data,
                ReportFormat.Html,
                jobId, dto.ReportCode),

                12 => GenerateReport(
                (List<StockPositionReportRowDto>)data,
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


        #region Quotation Comparative PDF Download

        [HttpPost]
        public async Task<IActionResult> QuotationComparativePdf([FromBody] QuotationComparativeReportRequestDto dto)
        {
            var rows = await _api.QuotationComparativeReportAsync(dto);
            if (rows == null || rows.Count == 0)
                return BadRequest(new { error = "No data found for the selected criteria." });

            var generator = new QuotationComparativePdfGenerator(_clientName);
            var pdfBytes  = generator.Generate(rows);

            return File(pdfBytes, "application/pdf",
                $"QuotationComparative_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }

        #endregion


        #region Report Definition

        #region Generator Register
        private ReportResult GenerateReport<T>(List<T> data, ReportFormat format, string jobId, int? ReportCode)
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
                        var def = _definationHelper.BuildPurchaseOrderDetailsReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"PurchaseOrderDetails_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 2:
                    {
                        var def = _definationHelper.BuildPurchaseOrderLOIReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"PurchaseOrderLOI_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 3:
                    {
                        var def = _definationHelper.BuildContractorChargeableReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"ContractorChargeable_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }


                case 4:
                    {
                        var def = _definationHelper.BuildIndentReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"Indent_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 5:
                    {
                        var def = _definationHelper.BuildNRGP_RGPReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"NRGP_RGP_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 6:
                    {
                        var def = _definationHelper.BuildPendingPOReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"PendingPO_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 7:
                    {
                        var def = _definationHelper.BuildPendingPRReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"PendingPR_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 8:
                    {
                        var def = _definationHelper.BuildReceiptRegisterReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"ReceiptRegister_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 9:
                    {
                        var def = _definationHelper.BuildStockInventoryReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"StockInventory_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 10:
                    {
                        var def = _definationHelper.BuildStockLedgerSummaryReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"StockLedgerSummary_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 11:
                    {
                        var def = _definationHelper.BuildPurchaseOrderRegisterReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"PurchaseOrderRegister_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 12:
                    {
                        var def = _definationHelper.BuildStockPositionReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"StockPositionReceiptIssue_{DateTime.Now:yyyyMMddHHmmss}",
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
