using DigisureERP.Application.DTOs.Finance.Reports;
using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;

//==============================UI@Controllers================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Reports;
[Authorize]
[Module("Finance")]
[Route("finance/reports/subledger/[action]")]
public class SubLedgerTrialBalanceController : Controller
{
    private readonly FinanceApiClient _api;
    public SubLedgerTrialBalanceController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index(string? ledgerCode = null, string? fromDate = null, string? toDate = null)
    {
        ViewData["Title"] = "Sub-Ledger Trial Balance";
        var today = DateTime.Today;
        ViewBag.PreselectedLedger  = ledgerCode ?? string.Empty;
        ViewBag.FromDate           = fromDate ?? new DateTime(today.Year, 4, 1).ToString("yyyy-MM-dd");
        ViewBag.ToDate             = toDate   ?? today.ToString("yyyy-MM-dd");
        ViewBag.ShowZeroBalances   = false;
        return View("~/Views/Finance/Reports/SubLedgerTrialBalance/Index.cshtml");
    }
    #endregion

    #region GetData
    [HttpGet]
    public async Task<IActionResult> GetData(string ledgerCode, DateTime fromDate, DateTime toDate, bool showZeroBalances = false)
    {
        try
        {
            var result = await _api.GetSubLedgerTrialBalanceAsync(ledgerCode, fromDate, toDate, showZeroBalances);
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion

    #region GetLedgers
    [HttpGet]
    public async Task<IActionResult> GetLedgers()
    {
        try
        {
            var result = await _api.GetAvailableLedgersAsync();
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion

    #region ExportPdf
    [HttpGet]
    public async Task<IActionResult> ExportPdf(string ledgerCode, DateTime fromDate, DateTime toDate, bool showZeroBalances = false)
    {
        var result = await _api.GetSubLedgerTrialBalanceAsync(ledgerCode, fromDate, toDate, showZeroBalances);
        if (!result.Success || result.Data == null)
            return Content(result.Message ?? "No data.");

        var summary = result.Summary;
        var rows    = result.Data;

        using var doc = new PdfDocument();
        doc.PageSettings.Size        = PdfPageSize.A4;
        doc.PageSettings.Orientation = PdfPageOrientation.Landscape;
        doc.PageSettings.Margins.All = 20f;

        var fTitle  = new PdfStandardFont(PdfFontFamily.Helvetica, 11f, PdfFontStyle.Bold);
        var fSub    = new PdfStandardFont(PdfFontFamily.Helvetica,  9f, PdfFontStyle.Regular);
        var fBold   = new PdfStandardFont(PdfFontFamily.Helvetica,  8f, PdfFontStyle.Bold);
        var fNormal = new PdfStandardFont(PdfFontFamily.Helvetica,  8f, PdfFontStyle.Regular);

        var bBlack     = new PdfSolidBrush(new PdfColor(0, 0, 0));
        var bHeaderBg  = new PdfSolidBrush(new PdfColor(30, 41, 59));
        var bHeaderFg  = new PdfSolidBrush(new PdfColor(255, 255, 255));
        var bAltRow    = new PdfSolidBrush(new PdfColor(248, 249, 250));
        var bTotalBg   = new PdfSolidBrush(new PdfColor(224, 231, 255));
        var penBlack   = new PdfPen(new PdfColor(0, 0, 0), 0.5f);
        var penLight   = new PdfPen(new PdfColor(200, 200, 200), 0.3f);

        const float pageW  = 801.89f;
        const float pageH  = 555.28f;
        const float rowH   = 16f;
        const float hdrH   = 18f;

        // column widths
        float cCode   = 120f;
        float cName   = 180f;
        float cNum    = (pageW - cCode - cName) / 6f; // 6 numeric columns
        float[] cw    = { cCode, cName, cNum, cNum, cNum, cNum, cNum, cNum };
        string[] ch   = { "Account Code", "Sub-Account Name", "Opening Dr (Rs.)", "Opening Cr (Rs.)", "Debit Tx (Rs.)", "Credit Tx (Rs.)", "Closing Dr (Rs.)", "Closing Cr (Rs.)" };

        string Fmt(decimal v) => v.ToString("N2");

        var fmtCenter = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
        var fmtLeft   = new PdfStringFormat(PdfTextAlignment.Left,   PdfVerticalAlignment.Middle);
        var fmtRight  = new PdfStringFormat(PdfTextAlignment.Right,  PdfVerticalAlignment.Middle);

        // top header height: title(14) + subtitle(13) + fy(13) + gap(10) + colheader(hdrH)
        const float topUsed = 14f + 13f + 13f + 10f + hdrH;

        // page-break pre-pass (totals row on last page)
        var pageBreaks = new List<int> { 0 };
        float yFill = topUsed;
        for (int i = 0; i < rows.Count; i++)
        {
            float needed = rowH + (i == rows.Count - 1 ? rowH : 0); // totals row after last data row
            if (yFill + needed > pageH && i > pageBreaks[^1])
            {
                pageBreaks.Add(i);
                yFill = topUsed;
            }
            yFill += rowH;
        }
        int totalPages = pageBreaks.Count;

        void DrawPageHeader(PdfPage page, int pageNum)
        {
            var g = page.Graphics;
            float w = pageW;
            float y = 0f;

            g.DrawString(summary.CompanyName, fTitle, bBlack,
                new RectangleF(0, y, w, 14f), new PdfStringFormat(PdfTextAlignment.Center));
            y += 14f;

            g.DrawString("Sub-Ledger Trial Balance", fSub, bBlack,
                new RectangleF(0, y, w, 13f), new PdfStringFormat(PdfTextAlignment.Center));
            y += 13f;

            string ledgerInfo = string.IsNullOrEmpty(summary.LedgerName)
                ? summary.LedgerCode
                : $"[{summary.LedgerCode}]  {summary.LedgerName}";
            if (!string.IsNullOrEmpty(summary.FinancialYear))
                ledgerInfo += $"   |   FY: {summary.FinancialYear}";
            if (totalPages > 1)
                ledgerInfo += $"   |   Page {pageNum} of {totalPages}";
            g.DrawString(ledgerInfo, fSub, bBlack,
                new RectangleF(0, y, w, 13f), new PdfStringFormat(PdfTextAlignment.Center));
            y += 13f + 10f;

            // column header row
            g.DrawRectangle(bHeaderBg, new RectangleF(0, y, w, hdrH));
            float x = 0f;
            for (int i = 0; i < cw.Length; i++)
            {
                g.DrawString(ch[i], fBold, bHeaderFg,
                    new RectangleF(x + 2f, y, cw[i] - 4f, hdrH), fmtCenter);
                x += cw[i];
            }
        }

        void DrawDataRow(PdfGraphics g, float y, int idx, Finance_SubLedgerTrialBalanceItemDto row)
        {
            bool alt = idx % 2 == 1;
            if (alt) g.DrawRectangle(bAltRow, new RectangleF(0, y, pageW, rowH));
            g.DrawRectangle(penLight, new RectangleF(0, y, pageW, rowH));

            float x = 0f;
            g.DrawString(row.Code, fNormal, bBlack, new RectangleF(x + 2f, y, cw[0] - 4f, rowH), fmtLeft); x += cw[0];
            g.DrawString(row.Name, fNormal, bBlack, new RectangleF(x + 2f, y, cw[1] - 4f, rowH), fmtLeft); x += cw[1];
            g.DrawString(Fmt(row.OpeningDr), fNormal, bBlack, new RectangleF(x + 2f, y, cw[2] - 4f, rowH), fmtRight); x += cw[2];
            g.DrawString(Fmt(row.OpeningCr), fNormal, bBlack, new RectangleF(x + 2f, y, cw[3] - 4f, rowH), fmtRight); x += cw[3];
            g.DrawString(Fmt(row.TxDr),      fNormal, bBlack, new RectangleF(x + 2f, y, cw[4] - 4f, rowH), fmtRight); x += cw[4];
            g.DrawString(Fmt(row.TxCr),      fNormal, bBlack, new RectangleF(x + 2f, y, cw[5] - 4f, rowH), fmtRight); x += cw[5];
            g.DrawString(Fmt(row.ClosingDr), fNormal, bBlack, new RectangleF(x + 2f, y, cw[6] - 4f, rowH), fmtRight); x += cw[6];
            g.DrawString(Fmt(row.ClosingCr), fNormal, bBlack, new RectangleF(x + 2f, y, cw[7] - 4f, rowH), fmtRight);
        }

        void DrawTotalsRow(PdfGraphics g, float y)
        {
            g.DrawRectangle(bTotalBg,  new RectangleF(0, y, pageW, rowH));
            g.DrawRectangle(penBlack,  new RectangleF(0, y, pageW, rowH));
            float x = 0f;
            g.DrawString("TOTAL", fBold, bBlack, new RectangleF(x + 2f, y, cw[0] + cw[1] - 4f, rowH), fmtLeft);
            x += cw[0] + cw[1];
            g.DrawString(Fmt(summary.TotalOpeningDr), fBold, bBlack, new RectangleF(x + 2f, y, cw[2] - 4f, rowH), fmtRight); x += cw[2];
            g.DrawString(Fmt(summary.TotalOpeningCr), fBold, bBlack, new RectangleF(x + 2f, y, cw[3] - 4f, rowH), fmtRight); x += cw[3];
            g.DrawString(Fmt(summary.TotalTxDr),      fBold, bBlack, new RectangleF(x + 2f, y, cw[4] - 4f, rowH), fmtRight); x += cw[4];
            g.DrawString(Fmt(summary.TotalTxCr),      fBold, bBlack, new RectangleF(x + 2f, y, cw[5] - 4f, rowH), fmtRight); x += cw[5];
            g.DrawString(Fmt(summary.TotalClosingDr), fBold, bBlack, new RectangleF(x + 2f, y, cw[6] - 4f, rowH), fmtRight); x += cw[6];
            g.DrawString(Fmt(summary.TotalClosingCr), fBold, bBlack, new RectangleF(x + 2f, y, cw[7] - 4f, rowH), fmtRight);
        }

        // render pages
        int pageIdx = 0;
        PdfPage? currentPage = null;
        PdfGraphics? g2 = null;
        float yPos = 0f;

        for (int i = 0; i < rows.Count; i++)
        {
            if (pageBreaks.Contains(i))
            {
                pageIdx = pageBreaks.IndexOf(i) + 1;
                currentPage = doc.Pages.Add();
                g2 = currentPage.Graphics;
                DrawPageHeader(currentPage, pageIdx);
                yPos = topUsed;
            }

            DrawDataRow(g2!, yPos, i, rows[i]);
            yPos += rowH;

            if (i == rows.Count - 1)
                DrawTotalsRow(g2!, yPos);
        }

        // empty result — still produce one page
        if (rows.Count == 0)
        {
            var pg = doc.Pages.Add();
            DrawPageHeader(pg, 1);
            pg.Graphics.DrawString("No data found for the selected criteria.",
                fNormal, bBlack, new RectangleF(0, topUsed + 10f, pageW, 20f),
                new PdfStringFormat(PdfTextAlignment.Center));
        }

        using var ms = new MemoryStream();
        doc.Save(ms);
        string fileName = $"SubLedger_Trial_Balance_{ledgerCode}_{fromDate:ddMMyyyy}_{toDate:ddMMyyyy}.pdf";
        return File(ms.ToArray(), "application/pdf", fileName);
    }
    #endregion
}
