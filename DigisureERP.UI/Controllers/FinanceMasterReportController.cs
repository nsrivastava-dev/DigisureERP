using DigisureERP.Application.DTOs;
using DigisureERP.ReportRenderer;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DigisureERP.UI.Controllers
{
    [Authorize]
    public class FinanceMasterReportController : Controller
    {
        private readonly DigisureERPApiClient _api;
        private readonly IReportRenderer _reportRenderer;

        public FinanceMasterReportController(DigisureERPApiClient api, IReportRenderer reportRenderer)
        {
            _api = api;
            _reportRenderer = reportRenderer;
        }

        public IActionResult ReportAccountList()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ReportExcel([FromBody] Request_Report_AccountMasterListDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            var data = await _api.GetAccountListReportAsync(dto) ?? [];

            _ = Task.Run(() =>
            {
                try
                {
                    var result = GenerateReport(data, ReportFormat.Excel, jobId);

                    ReportProgressStore.Complete(jobId, result.Bytes, result.FileName, result.ContentType);
                }
                catch (Exception ex)
                {
                    ReportProgressStore.Fail(jobId, ex.Message);
                }
            });
            return Json(new { jobId });
        }
        [HttpPost]
        public async Task<IActionResult> ReportPdf([FromBody] Request_Report_AccountMasterListDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            var data = await _api.GetAccountListReportAsync(dto) ?? [];

            _ = Task.Run(() =>
            {
                try
                {
                    var result = GenerateReport(
                        data,
                        ReportFormat.Pdf,
                        jobId);

                    ReportProgressStore.Complete(
                        jobId,
                        result.Bytes,
                        result.FileName,
                        result.ContentType);
                }
                catch (Exception ex)
                {
                    ReportProgressStore.Fail(jobId, ex.Message);
                }
            });

            return Json(new { jobId });
        }
        [HttpPost]
        public async Task<IActionResult> ReportText([FromBody] Request_Report_AccountMasterListDto dto)
        {
            var jobId = ReportProgressStore.CreateJob();

            var data = await _api.GetAccountListReportAsync(dto) ?? [];

            _ = Task.Run(() =>
            {
                try
                {
                    var result = GenerateReport(
                        data,
                        ReportFormat.Text,
                        jobId);

                    ReportProgressStore.Complete(
                        jobId,
                        result.Bytes,
                        result.FileName,
                        result.ContentType);
                }
                catch (Exception ex)
                {
                    ReportProgressStore.Fail(jobId, ex.Message);
                }
            });

            return Json(new { jobId });
        }
        [HttpPost]
        public async Task<IActionResult> ReportHTML([FromBody] Request_Report_AccountMasterListDto dto)
        {
            var data = await _api.GetAccountListReportAsync(dto) ?? [];

            var result = GenerateReport(
                data,
                ReportFormat.Html,
                Guid.NewGuid().ToString());

            return Content(
                System.Text.Encoding.UTF8.GetString(result.Bytes),
                "text/html");
        }

        private ReportResult GenerateReport(List<Report_AccountMasterListDto> data, ReportFormat format, string jobId)
        {
            ReportProgressStore.Update(
                jobId,
                10,
                "Preparing report...");

            var def = BuildReportDefinition();

            ReportProgressStore.Update(
                jobId,
                50,
                "Generating report...");

            var result =
                _reportRenderer.Render<Report_AccountMasterListDto>(
                    format: format,
                    data: data,
                    def: def,
                    dateRange: null,
                    fileName: $"AccountMasterList_{DateTime.Now:yyyyMMddHHmmss}",
                    jobId: jobId);

            ReportProgressStore.Update(
                jobId,
                100,
                "Completed");

            return result;
        }

        private ReportDefinition BuildReportDefinition()
        {
            var def = new ReportDefinition
            {
                Headers =
                [
                    new ReportTextLine
                    {
                        Text = "HPCL BIOFUELS LIMITED",
                        Align = TextAlign.Center
                    },
                    new ReportTextLine
                    {
                        Text = "Accounts Master List",
                        Align = TextAlign.Center
                    }
                ],

                DetailLinesPerRecord = 1,

                PageSettings = new PageSettings
                {
                    PageLength = 67,
                    PageWidth = 125,
                    TopMargin = 2,
                    BottomMargin = 2,

                    ShowColumnSeparator = false,
                    ShowRowSeparator = false,
                    ShowColumnHeaderSeparator = true,

                    ShowPageTotal = false,
                    ShowRecordCount = true,
                    ShowGroupTotal = false,
                    ShowGrandTotal = false
                }
            };

            def.Columns.AddRange(BuildColumns());

            def.GroupBy.Add(new GroupDefinition
            {
                GroupName = "Account Ledger",
                KeySelector = row =>
                {
                    var dr = (DataRow)row;

                    return $"{dr["AccountLedgerCode"]} - {dr["AccountLedgerCodeName"]}";
                }
            });
            return def;
        }

        private List<ReportColumn> BuildColumns()
        {
            int count = 1;
            return
            [
                ReportDefHelper.GetReportColumn("Account Code","AccountCode",count++),
                ReportDefHelper.GetReportColumn("Account Name","AccountName",count++),
                ReportDefHelper.GetReportColumn("Old Code","OldCode",count++),
                ReportDefHelper.GetReportColumn("Creation Date","CreationDate",count++,Align:TextAlign.Center),

                //new ReportColumn
                //{
                //    Header = "Account Name",
                //    Width = 55,
                //    Align = TextAlign.Left,
                //    ColumnSerial = 2,
                //    DetailLineNumber = 1,
                //    ValueSelector = r => ((DataRow)r)["AccountName"]
                //},

                //new ReportColumn
                //{
                //    Header = "Old Code",
                //    Width = 15,
                //    Align = TextAlign.Left,
                //    ColumnSerial = 3,
                //    DetailLineNumber = 1,
                //    ValueSelector = r => ((DataRow)r)["OldCode"]
                //},

                //new ReportColumn
                //{
                //    Header = "Creation Date",
                //    Width = 15,
                //    Align = TextAlign.Center,
                //    ColumnSerial = 4,
                //    DetailLineNumber = 1,
                //    ValueSelector = r => ((DataRow)r)["CreationDate"]
                //}
            ];
        }
    }
}
