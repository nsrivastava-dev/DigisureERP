using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Reports.Finance;
using DigisureERP.ReportRenderer;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DigisureERP.UI.Controllers.Reports.Finance
{
    [Authorize]
    [Module("Finance")]
    [Route("Finance/Reports/[action]")]
    public class FinanceReportController : Controller
    {

        #region Initialization 
        private readonly DigisureERPApiClient _api;
        private readonly IReportRenderer _reportRenderer;
        private readonly DefinationHelper _definationHelper;
        private readonly string _clientName;
        public FinanceReportController(DigisureERPApiClient api, IReportRenderer reportRenderer,IConfiguration configuration, DefinationHelper definationHelper)
        {
            _api = api;
            _reportRenderer = reportRenderer;
            _clientName = configuration["CustomerName"] ?? string.Empty;
            _definationHelper = definationHelper;
        }
        #endregion



        public IActionResult FinanceDirectPurchaseReport()
        {

            return View("~/Views/Reports/Finance/FinanceDirectPurchaseReport.cshtml");
        }


        public IActionResult FinanceSalesRegisterReport()
        {

            return View("~/Views/Reports/Finance/FinanceSalesRegisterReport.cshtml");
        }
        public IActionResult FinancePurchaseRegisterReport()
        {

            return View("~/Views/Reports/Finance/FinancePurchaseRegisterReport.cshtml");
        }

        //public IActionResult FinanceFreightRegisterReport()
        //{

        //    return View("~/Views/Reports/Finance/FinanceFreightRegisterReport.cshtml");
        //}

        public IActionResult FinanceFreightRegisterReport1()
        {

            return View("~/Views/Reports/Finance/FinanceFreightRegisterReport1.cshtml");
        }


        #region Report Type

        #region Excel Report

        [HttpPost]
        public async Task<IActionResult> ReportExcel([FromBody] DirectPurchaseReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();
            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.DirectPurchaseReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.SalesRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.PurchaseRegisterReportAsync(dto) ?? [];
            }
            //if (dto.ReportCode == 4)
            //{
            //    data = await _api.FreightRegisterReportAsync(dto) ?? [];
            //}
            if (dto.ReportCode == 5)
            {
                data = await _api.FreightRegisterReportAsync1(dto) ?? [];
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
                                    (List<DirectPurchaseReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 2:
                            {
                                var result = GenerateReport(
                                    (List<SalesRegisterReportResponseDto>)data,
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
                                    (List<PurchaseRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        //case 4:
                        //    {
                        //        var result = GenerateReport(
                        //            (List<FreightRegisterReportResponseDto>)data,
                        //            ReportFormat.Excel,
                        //            jobId, dto.ReportCode);

                        //        bytes = result.Bytes;
                        //        fileName = result.FileName;
                        //        contentType = result.ContentType;
                        //        break;
                        //    }
                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<FreightRegisterReportResponseDto1>)data,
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
        public async Task<IActionResult> ReportPdf([FromBody] DirectPurchaseReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.DirectPurchaseReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.SalesRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.PurchaseRegisterReportAsync(dto) ?? [];
            }
            //if (dto.ReportCode == 4)
            //{
            //    data = await _api.FreightRegisterReportAsync(dto) ?? [];
            //}
            if (dto.ReportCode == 5)
            {
                data = await _api.FreightRegisterReportAsync1(dto) ?? [];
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
                                    (List<DirectPurchaseReportResponseDto>)data,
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
                                    (List<SalesRegisterReportResponseDto>)data,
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
                                    (List<PurchaseRegisterReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        //case 4:
                        //    {
                        //        var result = GenerateReport(
                        //            (List<FreightRegisterReportResponseDto>)data,
                        //            ReportFormat.Pdf,
                        //            jobId, dto.ReportCode);

                        //        bytes = result.Bytes;
                        //        fileName = result.FileName;
                        //        contentType = result.ContentType;
                        //        break;
                        //    }
                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<FreightRegisterReportResponseDto1>)data,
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
        public async Task<IActionResult> ReportText([FromBody] DirectPurchaseReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.DirectPurchaseReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.SalesRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.PurchaseRegisterReportAsync(dto) ?? [];
            }
            //if (dto.ReportCode == 4)
            //{
            //    data = await _api.FreightRegisterReportAsync(dto) ?? [];
            //}
            if (dto.ReportCode == 5)
            {
                data = await _api.FreightRegisterReportAsync1(dto) ?? [];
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
                                    (List<DirectPurchaseReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }

                        case 2:
                            {
                                var result = GenerateReport(
                                    (List<SalesRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 3:
                            {
                                var result = GenerateReport(
                                    (List<PurchaseRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId, dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        //case 4:
                        //    {
                        //        var result = GenerateReport(
                        //            (List<FreightRegisterReportResponseDto>)data,
                        //            ReportFormat.Text,
                        //            jobId, dto.ReportCode);

                        //        bytes = result.Bytes;
                        //        fileName = result.FileName;
                        //        contentType = result.ContentType;
                        //        break;
                        //    }
                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<FreightRegisterReportResponseDto1>)data,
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
        public async Task<IActionResult> ReportHTML([FromBody] DirectPurchaseReportRequestDto dto)
        {
            object data = new();

            switch (dto.ReportCode)
            {
                case 1:
                    data = await _api.DirectPurchaseReportAsync(dto) ?? [];
                    break;

                case 2:
                    data = await _api.SalesRegisterReportAsync(dto) ?? [];
                    break;
                case 3:
                    data = await _api.PurchaseRegisterReportAsync(dto) ?? [];
                    break;
                //case 4:
                //    data = await _api.FreightRegisterReportAsync(dto) ?? [];
                //    break;
                case 5:
                    data = await _api.FreightRegisterReportAsync1(dto) ?? [];
                    break;

                default:
                    throw new Exception("Invalid Report Code.");
            }

            var jobId = Guid.NewGuid().ToString();

            var result = dto.ReportCode switch
            {
                1 => GenerateReport(
                    (List<DirectPurchaseReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),

                2 => GenerateReport(
                    (List<SalesRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId ,dto.ReportCode),

                3 => GenerateReport(
                    (List<PurchaseRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId, dto.ReportCode),
                //4 => GenerateReport(
                //    (List<FreightRegisterReportResponseDto>)data,
                //    ReportFormat.Html,
                //    jobId, dto.ReportCode),
                5 => GenerateReport(
                    (List<FreightRegisterReportResponseDto1>)data,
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

        #region Report Definitation 

        #region Generator Register
        public ReportResult GenerateReport<T>(List<T> data, ReportFormat format, string jobId, int? ReportCode)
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
                        var def = _definationHelper.BuildDirectPurchaseReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"DirectPurchase_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 2:
                    {
                        var def = _definationHelper.BuildSalesRegisterReportDefinition();
                        result =
               _reportRenderer.Render<T>(
                   format: format,
                   data: data,
                   def: def,
                   dateRange: null,
                   fileName: $"SalesRegister_{DateTime.Now:yyyyMMddHHmmss}",
                   jobId: jobId);
                        break;
                    }

                case 3:
                    {
                        var def = _definationHelper.BuildPurchaseRegisterReportDefinition();
                        result =
              _reportRenderer.Render<T>(
                  format: format,
                  data: data,
                  def: def,
                  dateRange: null,
                  fileName: $"PurchaseRegister_{DateTime.Now:yyyyMMddHHmmss}",
                  jobId: jobId);
                        break;
                    }           
              //  case 4:
              //      {
              //          var def = _definationHelper.BuildFreightRegisterReportDefinition();
              //          result =
              //_reportRenderer.Render<T>(
              //    format: format,
              //    data: data,
              //    def: def,
              //    dateRange: null,
              //    fileName: $"FreightRegister_{DateTime.Now:yyyyMMddHHmmss}",
              //    jobId: jobId);
              //          break;
              //      }           
                case 5:
                    {
                        var def = _definationHelper.BuildFreightRegisterReport1Definition();
                        result =
              _reportRenderer.Render<T>(
                  format: format,
                  data: data,
                  def: def,
                  dateRange: null,
                  fileName: $"FreightRegister_{DateTime.Now:yyyyMMddHHmmss}",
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
