using System.Globalization;
using DigisureERP.Application.Common.Excel;
using DigisureERP.Application.Common.Export;
using DigisureERP.Application.DTOs.Finance.Activities;
using DigisureERP.Domain.Entities;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.XlsIO;

namespace DigisureERP.UI.Controllers.Finance.Activities;

[Authorize]
[Module("Finance")]
[Route("Finance/Activities/BankStatement/[action]")]
public class BankStatementController : Controller
{
    private readonly DigisureERPApiClient _api;
    public BankStatementController(DigisureERPApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Bank Statement";
        return View("~/Views/Finance/Activities/BankStatement/Index.cshtml");
    }
    #endregion

    #region ReportPdf
    [HttpGet]
    public async Task<IActionResult> ReportPdf()
    {
        var bytes = await _api.GetBankStatementPdfAsync();
        return File(bytes, PdfExporter.ContentType, $"BankStatement_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }
    #endregion

    #region ReportExcel
    [HttpGet]
    public async Task<IActionResult> ReportExcel()
    {
        var bytes = await _api.GetBankStatementExcelAsync();
        return File(bytes, ExcelExporter.ContentType, $"BankStatement_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }
    #endregion


    #region GetAll
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _api.GetBankStatementsAsync();
        return Json(new 
        { 
            result = data,
            count = data.Count 
        });
    }
    #endregion


    #region GetById
    [HttpGet]
    public async Task<IActionResult> GetById(int bsBank, DateTime bsDate, int bsSrNo)
    {
        try
        {
            var res = new BankStatementDto();
            var response = await _api.GetByIdBankStatementAsync(bsBank, bsDate, bsSrNo);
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
    public async Task<IActionResult> Create([FromBody] CreateBankStatementDto dto)
    {
        try 
        { 
            return Ok(await _api.CreateBankStatementAsync(dto)); 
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
    public async Task<IActionResult> Update(int bsBank, DateTime bsDate, int bsSrNo, [FromBody] UpdateBankStatementDto dto)
    {
        try
        { 
            return Ok(await _api.UpdateBankStatementAsync(bsBank, bsDate, bsSrNo, dto)); 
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
    public async Task<IActionResult> Delete(int bsBank, DateTime bsDate, int bsSrNo)
    {
        try
        {
            return Ok(await _api.DeleteBankStatementAsync(bsBank, bsDate, bsSrNo));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion


    #region Import helpers

    private static decimal ReadDecimal(IRange cell)
    {
        if (cell.HasNumber && !double.IsNaN(cell.Number))
            return (decimal)cell.Number;

        var txt = cell.DisplayText?.Trim();
        if (string.IsNullOrEmpty(txt)) return 0m;

        txt = txt.Replace(",", "");
        return decimal.TryParse(txt, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : 0m;
    }

    private static bool TryReadDate(IRange cell, out DateTime dt)
    {
        if (cell.HasDateTime) { dt = cell.DateTime; return true; }

        var s = cell.DisplayText?.Trim();
        string[] fmts = { "dd/MMM/yyyy", "dd/MM/yyyy", "d/M/yyyy", "dd-MMM-yyyy", "dd-MM-yyyy", "yyyy-MM-dd" };

        return DateTime.TryParseExact(s, fmts, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)
            || DateTime.TryParse(s, CultureInfo.GetCultureInfo("en-IN"), DateTimeStyles.None, out dt);
    }

    #endregion

    #region ImportFromExcel

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportFromExcel(
        IFormFile               file,
        int                     bankCode,
        DateTime                fromDate,
        DateTime                toDate,
        int                     headerLines,
        int                     sheetNumber,
        int                     dateCol,
        int                     descCol,
        int                     chqCol,
        bool                    separateCols,
        int?                    debitCol,
        int?                    creditCol,
        int?                    amountCol,
        int?                    drCrCol,
        string?                 debitSymbol,
        int?                    valueDateCol,
        bool                    numericChqOnly)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Please select a file." });

            var rows = new List<BankStatementImportRowDto>();

            using var engine    = new ExcelEngine();
            IApplication xlApp = engine.Excel;
            xlApp.DefaultVersion = ExcelVersion.Xlsx;

            using var stream   = file.OpenReadStream();
            IWorkbook workbook = xlApp.Workbooks.Open(stream);

            int sheetIdx = Math.Max(1, sheetNumber) - 1;
            if (sheetIdx >= workbook.Worksheets.Count)
                return BadRequest(new { error = $"Sheet number {sheetNumber} does not exist in the file." });

            IWorksheet ws = workbook.Worksheets[sheetIdx];

            int startRow = (headerLines >= 0 ? headerLines : 0) + 2; // VB6: headerLines + 2
            int lastRow  = ws.UsedRange.LastRow;

            string debSym = (debitSymbol ?? "DR").Trim().ToUpperInvariant();
            var dbg = $"startRow={startRow}, lastRow={lastRow}, headerLines={headerLines}, dateCol={dateCol}, " +
          $"cellText='{ws.Range[startRow, dateCol].DisplayText}', " +
          $"from={fromDate:yyyy-MM-dd}, to={toDate:yyyy-MM-dd}";
            for (int row = startRow; row <= lastRow; row++)
            {
                // Date column
                if (!TryReadDate(ws.Range[row, dateCol], out var txDate))
                    break; // VB6 stops when date is not valid

                txDate = txDate.Date;
                if (txDate < fromDate.Date || txDate > toDate.Date)
                    continue;

                // Amount + Dr/Cr
                decimal amount;
                bool dbCr;

                if (separateCols && debitCol.HasValue && creditCol.HasValue)
                {
                    decimal debitAmt = ReadDecimal(ws.Range[row, debitCol.Value]);
                    decimal creditAmt = ReadDecimal(ws.Range[row, creditCol.Value]);
                    if (debitAmt != 0m) { amount = debitAmt; dbCr = false; }
                    else { amount = creditAmt; dbCr = true; }
                }
                else if (amountCol.HasValue && drCrCol.HasValue)
                {
                    amount = ReadDecimal(ws.Range[row, amountCol.Value]);
                    var symbol = ws.Range[row, drCrCol.Value].DisplayText.Trim().ToUpperInvariant();
                    dbCr = symbol != debSym;
                }
                else
                    continue;

                if (amount == 0m)
                    continue; 

                // Description (max 80 chars)
                string desc = ws.Range[row, descCol].DisplayText.Trim();
                if (desc.Length > 80) desc = desc[..80];

                // Cheque No (max 16 chars, optionally numeric-only)
                string chq = ws.Range[row, chqCol].DisplayText.Trim();
                if (numericChqOnly)
                    chq = new string(chq.Where(char.IsDigit).ToArray());
                if (chq.Length > 16) chq = chq[..16];

                // Value date
                DateTime? valueDate = null;
                if (valueDateCol.HasValue && valueDateCol.Value > 0)
                {
                    if (TryReadDate(ws.Range[row, valueDateCol.Value], out var pvd))
                        valueDate = pvd.Date;
                }

                rows.Add(new BankStatementImportRowDto
                {
                    BsDate = txDate,
                    BsAmount = Math.Abs(amount),
                    BsDbCr = dbCr,
                    BsChqNo = string.IsNullOrEmpty(chq) ? null : chq,
                    BsDescription = string.IsNullOrEmpty(desc) ? null : desc,
                    BsValueDt = valueDate
                });
            }
            if (rows.Count == 0)
                return Ok(new { success = false, message = "No rows found in the selected date range. DEBUG: " + dbg });

            var dto = new BankStatementBulkImportDto
            {
                BsBank   = bankCode,
                FromDate = fromDate,
                ToDate   = toDate,
                Rows     = rows
            };

            var result = await _api.BulkImportBankStatementAsync(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    #endregion
}
