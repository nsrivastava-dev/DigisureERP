
using DigisureERP.Application.DTOs;
using DigisureERP.Application.DTOs.Reports.Finance;
using DigisureERP.Application.DTOs.Reports.HRMS;
using DigisureERP.ReportRenderer;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DigisureERP.UI.Controllers.Reports.HRMS
{
    [Authorize]
    [Module("HRMS")]
    [Route("HRMS/Reports/[action]")]
    public class HRMSReportController : Controller
    {
        private readonly DigisureERPApiClient _api;
        private readonly IReportRenderer _reportRenderer;
        private readonly DefinationHelper _definationHelper;
        private readonly string _clientName;

        public HRMSReportController(DigisureERPApiClient api, IReportRenderer reportRenderer, IConfiguration configuration, DefinationHelper definationHelper)
        {
            _api = api;
            _reportRenderer = reportRenderer;
            _clientName = configuration["CustomerName"] ?? string.Empty;
            _definationHelper = definationHelper;
        }
        public IActionResult EmployeeRegisterReport()
        {

            return View("~/Views/Reports/HRMS/EmployeeRegisterReport.cshtml");
        }
        public IActionResult EmployeeShiftReport()
        {

            return View("~/Views/Reports/HRMS/EmployeeShiftReport.cshtml");
        }
        public IActionResult EmployeeAttendanceReport()
        {
            return View("~/Views/Reports/HRMS/EmployeeAttendanceReport.cshtml");
        }
        public IActionResult EmployeeBasicDetailsReport()
        {

            return View("~/Views/Reports/HRMS/EmployeeBasicDetailsReport.cshtml");
        }
        public IActionResult EmployeeCTCReport()
        {

            return View("~/Views/Reports/HRMS/EmployeeCTCReport.cshtml");
        }
        public IActionResult SalaryRegisterReport()
        {

            return View("~/Views/Reports/HRMS/SalaryRegisterReport.cshtml");
        }
        public IActionResult ProvisionalMonthlySalaryRegister()
        {

            return View("~/Views/Reports/HRMS/ProvisionalMonthlySalaryRegisterReport.cshtml");
        }

        public IActionResult EmployeeAttendanceRegisterReport()
        {
            return View("~/Views/Reports/HRMS/EmployeeAttendanceRegisterReport.cshtml");
        }

        #region ReportType

        #region ReportExcel
        [HttpPost]
        public async Task<IActionResult> ReportExcel([FromBody] EmployeeRegisterReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();
            object data = new();
            //var data = await _api.EmployeeRegisterReportAsync(dto) ?? [];


            if (dto.ReportCode == 1)
            {
                data = await _api.EmployeeRegisterReportAsync(dto) ?? [];
            }
                if (dto.ReportCode == 2)
            {
                data = await _api.EmployeeCTCReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.SalaryRegsiterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 4)
            {
                data = await _api.ProvisionalMonthlySalaryRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 5)
            {
                data = await _api.EmployeeShiftReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 6)
            {
                data = await _api.EmployeeBasicDetailsReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 7)
            {
                data = await _api.EmployeeAttendanceReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 8)
            {
                data = await _api.EmployeeAttendanceRegisterReportAsync(dto) ?? [];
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
                                    (List<EmployeeRegisterReportResponseDto>)data,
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
                                    (List<EmployeeCTCReportResponseDto>)data,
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
                                    (List<SalaryRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 4:
                            {
                                var result = GenerateReport(
                                    (List<ProvisionalMonthlySalaryRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 5:
                            {
                                var result = GenerateReport(
                                    (List<EmployeeRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 6:
                            {
                                var result = GenerateReport(
                                    (List<EmployeeRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 7:
                            {
                                var result = GenerateReport(
                                    (List<EmployeeAttendanceReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<EmployeeAttendanceRegisterReportResponseDto>)data,
                                    ReportFormat.Excel,
                                    jobId,dto.ReportCode);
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

        #region ReportPDF
        [HttpPost]
        public async Task<IActionResult> ReportPdf([FromBody] EmployeeRegisterReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.EmployeeRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.EmployeeCTCReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.SalaryRegsiterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 4)
            {
                data = await _api.ProvisionalMonthlySalaryRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 5)
            {
                data = await _api.EmployeeShiftReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 6)
            {
                data = await _api.EmployeeBasicDetailsReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 7)
            {
                data = await _api.EmployeeAttendanceReportAsync(dto) ?? [];
            }

            if (dto.ReportCode == 8)
            {
                data = await _api.EmployeeAttendanceRegisterReportAsync(dto) ?? [];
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
                                    (List<EmployeeRegisterReportResponseDto>)data,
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
                                    (List<EmployeeCTCReportResponseDto>)data,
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
                                    (List<SalaryRegisterReportResponseDto>)data,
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
                                    (List<ProvisionalMonthlySalaryRegisterReportResponseDto>)data,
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
                                    (List<EmployeeRegisterReportResponseDto>)data,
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
                                    (List<EmployeeRegisterReportResponseDto>)data,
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
                                    (List<EmployeeAttendanceReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                            
                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<EmployeeAttendanceRegisterReportResponseDto>)data,
                                    ReportFormat.Pdf,
                                    jobId,dto.ReportCode);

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

        #region ReportText
        [HttpPost]
        public async Task<IActionResult> ReportText([FromBody] EmployeeRegisterReportRequestDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            object data = new();
            if (dto.ReportCode == 1)
            {
                data = await _api.EmployeeRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 2)
            {
                data = await _api.EmployeeCTCReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 3)
            {
                data = await _api.SalaryRegsiterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 4)
            {
                data = await _api.ProvisionalMonthlySalaryRegisterReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 5)
            {
                data = await _api.EmployeeShiftReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 6)
            {
                data = await _api.EmployeeBasicDetailsReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 7)
            {
                data = await _api.EmployeeAttendanceReportAsync(dto) ?? [];
            }
            if (dto.ReportCode == 8)
            {
                data = await _api.EmployeeAttendanceRegisterReportAsync(dto) ?? [];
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
                                    (List<EmployeeRegisterReportResponseDto>)data,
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
                                    (List<EmployeeCTCReportResponseDto>)data,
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
                                    (List<SalaryRegisterReportResponseDto>)data,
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
                                    (List<ProvisionalMonthlySalaryRegisterReportResponseDto>)data,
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
                                    (List<EmployeeRegisterReportResponseDto>)data,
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
                                    (List<EmployeeRegisterReportResponseDto>)data,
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
                                    (List<EmployeeAttendanceReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

                                bytes = result.Bytes;
                                fileName = result.FileName;
                                contentType = result.ContentType;
                                break;
                            }
                        case 8:
                            {
                                var result = GenerateReport(
                                    (List<EmployeeAttendanceRegisterReportResponseDto>)data,
                                    ReportFormat.Text,
                                    jobId,dto.ReportCode);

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
        public async Task<IActionResult> ReportHTML([FromBody] EmployeeRegisterReportRequestDto dto)
        {
            object data = new();

            switch (dto.ReportCode)
            {
                case 1:
                    data = await _api.EmployeeRegisterReportAsync(dto) ?? [];
                    break;

                case 2:
                    data = await _api.EmployeeCTCReportAsync(dto) ?? [];
                    break;
                case 3:
                    data = await _api.SalaryRegsiterReportAsync(dto) ?? [];
                    break;
                case 4:
                    data = await _api.ProvisionalMonthlySalaryRegisterReportAsync(dto) ?? [];
                    break;
                case 5:
                    data = await _api.EmployeeShiftReportAsync(dto) ?? [];
                    break;
                case 6:
                    data = await _api.EmployeeBasicDetailsReportAsync(dto) ?? [];
                    break;
                case 7:
                    data = await _api.EmployeeAttendanceReportAsync(dto) ?? [];
                    break;
                case 8:
                    data = await _api.EmployeeAttendanceRegisterReportAsync(dto) ?? [];
                    break;

                default:
                    throw new Exception("Invalid Report Code.");
            }

            var jobId = Guid.NewGuid().ToString();

            var result = dto.ReportCode switch
            {
                1 => GenerateReport(
                    (List<EmployeeRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),

                2 => GenerateReport(
                    (List<EmployeeCTCReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),
                3 => GenerateReport(
                    (List<SalaryRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),
                4 => GenerateReport(
                    (List<ProvisionalMonthlySalaryRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),
                5 => GenerateReport(
                    (List<EmployeeRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),
                6 => GenerateReport(
                    (List<EmployeeRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),
                7 => GenerateReport(
                    (List<EmployeeAttendanceReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),
                8 => GenerateReport(
                    (List<EmployeeAttendanceRegisterReportResponseDto>)data,
                    ReportFormat.Html,
                    jobId,dto.ReportCode),

                _ => throw new Exception("Invalid Report Code.")
            };
            return Content(
                System.Text.Encoding.UTF8.GetString(result.Bytes),
                "text/html");
        }
        #endregion
        #endregion

        #region HRMS Report Generator

        public ReportResult GenerateReport<T>(List<T> data, ReportFormat format, string jobId, int? ReportCode)
        {
            ReportProgressStore.Update(jobId, 10, "Preparing report...");
            ReportResult result;

            switch (ReportCode)
            {
                // 1. Employee Register
                case 1:
                    {
                        var def = _definationHelper.BuildEmployeeRegsiterReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"EmployeeRegister_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                // 2. Employee CTC
                case 2:
                    {
                        var def = _definationHelper.BuildEmployeeCTCReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"EmployeeCTC_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                // 3. Salary Register
                case 3:
                    {
                        var def = _definationHelper.BuildSalaryRegisterReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"SalaryRegister_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                // 4. Provisional Monthly Salary Register
                case 4:
                    {
                        var def =
                            _definationHelper
                                .BuildProvisionalMonthlySalaryRegisterReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName:
                                $"ProvisionalMonthlySalaryRegister_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                // 5. Employee Shift
                case 5:
                    {
                        var def = _definationHelper.BuildEmployeeShiftReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"EmployeeShift_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                // 6. Employee Basic Details
                case 6:
                    {
                        var def =
                            _definationHelper.BuildEmployeeBasicDetailsReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"EmployeeBasicDetails_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                // 7. Attendance Report
                case 7:
                    {
                        var def = _definationHelper.BuildAttendanceReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"AttendanceReport_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                // 7. Attendance Register Report
                case 8:
                    {
                        var def = _definationHelper.BuildAttendanceRegisterReportDefinition();

                        result = _reportRenderer.Render<T>(
                            format: format,
                            data: data,
                            def: def,
                            dateRange: null,
                            fileName: $"AttendanceRegisterReport_{DateTime.Now:yyyyMMddHHmmss}",
                            jobId: jobId);

                        break;
                    }

                default:
                    throw new Exception("Invalid HRMS Report Code.");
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
    }
}
