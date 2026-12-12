using DigisureERP.UI.Filters;
using DigisureERP.UI.Services.Finance.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Tables;

//==============================UI@Controllers================================
//== AUTHOR NAME : Raja
//== CREATE DATE : 24 Sep 2026
//============================================================================
namespace DigisureERP.UI.Controllers.Finance.Reports;
[Authorize]
[Module("Finance")]
[Route("finance/reports/accountstatement/[action]")]
public class AccountStatementController : Controller
{
    private readonly FinanceApiClient _api;
    public AccountStatementController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index(string? accountCode = null, string? fromDate = null, string? toDate = null)
    {
        ViewData["Title"] = "Account Statement";
        var today = DateTime.Today;
        ViewBag.PreselectedAccount = accountCode ?? string.Empty;
        ViewBag.FromDate = fromDate ?? new DateTime(today.Year, 4, 1).ToString("yyyy-MM-dd");
        ViewBag.ToDate   = toDate   ?? today.ToString("yyyy-MM-dd");
        return View("~/Views/Finance/Reports/AccountStatement/Index.cshtml");
    }
    #endregion

    #region GetData
    [HttpGet]
    public async Task<IActionResult> GetData(string accountCode, DateTime fromDate, DateTime toDate, bool onlyPosted = false, bool showContra = true)
    {
        try
        {
            var result = await _api.GetAccountStatementAsync(accountCode, fromDate, toDate, onlyPosted, showContra);
            return Json(result);
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    #endregion

    #region GetAccounts
    [HttpGet]
    public async Task<IActionResult> GetAccounts(string? searchTerm = null)
    {
        try
        {
            var result = await _api.GetAccountsListAsync(searchTerm);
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
    public async Task<IActionResult> ExportPdf(string accountCode, DateTime fromDate, DateTime toDate, bool onlyPosted = false, bool showContra = true)
    {
        var result = await _api.GetAccountStatementAsync(accountCode, fromDate, toDate, onlyPosted, showContra);
        if (!result.Success || result.Summary == null)
            return Content(result.Message ?? "No data.");

        var summary = result.Summary;
        var rows    = result.Data;

        using var doc = new PdfDocument();
        doc.PageSettings.Size        = PdfPageSize.A4;
        doc.PageSettings.Orientation = PdfPageOrientation.Landscape;
        doc.PageSettings.Margins.All = 20f;

        // ── fonts ──────────────────────────────────────────────────────────
        var fTitle  = new PdfStandardFont(PdfFontFamily.Helvetica, 11f, PdfFontStyle.Bold);
        var fSub    = new PdfStandardFont(PdfFontFamily.Helvetica,  9f, PdfFontStyle.Regular);
        var fBold   = new PdfStandardFont(PdfFontFamily.Helvetica,  8f, PdfFontStyle.Bold);
        var fNormal = new PdfStandardFont(PdfFontFamily.Helvetica,  8f, PdfFontStyle.Regular);
        var fSmall  = new PdfStandardFont(PdfFontFamily.Helvetica,  7f, PdfFontStyle.Regular);

        // ── brushes / pens ─────────────────────────────────────────────────
        var bkBlack   = new PdfSolidBrush(new PdfColor(Color.Black));
        var bkGray    = new PdfSolidBrush(new PdfColor(Color.FromArgb(240, 240, 240)));
        var bkHeader  = new PdfSolidBrush(new PdfColor(Color.FromArgb(37, 99, 235)));
        var bkWhite   = new PdfSolidBrush(new PdfColor(Color.White));
        var bkAlt     = new PdfSolidBrush(new PdfColor(Color.FromArgb(248, 250, 252)));
        var penBorder = new PdfPen(new PdfColor(Color.FromArgb(200, 200, 200)), 0.4f);
        var penBold   = new PdfPen(new PdfColor(Color.Black), 0.6f);

        // ── formats ────────────────────────────────────────────────────────
        var fmtL  = new PdfStringFormat { Alignment = PdfTextAlignment.Left,   LineAlignment = PdfVerticalAlignment.Middle };
        var fmtC  = new PdfStringFormat { Alignment = PdfTextAlignment.Center, LineAlignment = PdfVerticalAlignment.Middle };
        var fmtR  = new PdfStringFormat { Alignment = PdfTextAlignment.Right,  LineAlignment = PdfVerticalAlignment.Middle };
        var fmtLT = new PdfStringFormat { Alignment = PdfTextAlignment.Left,   LineAlignment = PdfVerticalAlignment.Top };
        var fmtLW = new PdfStringFormat { Alignment = PdfTextAlignment.Left,   LineAlignment = PdfVerticalAlignment.Top, WordWrap = PdfWordWrapType.Word };

        // ── layout constants ───────────────────────────────────────────────
        const float pageW   = 801.89f;   // A4 landscape - 40 margins
        const float pageH   = 555.28f;
        const float minRowH = 16f;
        const float hdrRowH = 18f;
        const float topUsed = 14f + 12f + 13f + 20f + hdrRowH; // page header block

        // column widths — sum = pageW; "Rs." replaces "₹" (Helvetica lacks the glyph)
        float[] cw = { 28f, 32f, 68f, 108f, 46f, 54f, 54f, 76f, 76f, 80f, 36f,
                        pageW - 28f-32f-68f-108f-46f-54f-54f-76f-76f-80f-36f };
        string[] ch = { "#", "Book", "Date", "Voucher Type", "Vch #", "Chq #", "Ref #",
                         "Debit (Rs.)", "Credit (Rs.)", "Balance (Rs.)", "Dr/Cr", "Narration" };
        bool[] cr   = { false, false, false, false, true, false, false, true, true, true, false, false };

        // ── helpers ────────────────────────────────────────────────────────
        string FmtAmt(decimal v)  => v == 0 ? "-" : v.ToString("N2");
        string FmtBal(decimal v)  => v.ToString("N2");   // always show 0.00 for balances
        string FmtDate(DateTime d) => d.ToString("dd-MMM-yyyy");

        // pre-compute each row's height from narration text
        float NarW = cw[11] - 4f;
        float[] rowHeights = rows.Select(r => {
            if (string.IsNullOrWhiteSpace(r.Narration)) return minRowH;
            var sz = fNormal.MeasureString(r.Narration, new SizeF(NarW, 10000f));
            return Math.Max(minRowH, sz.Height + 6f);
        }).ToArray();

        // ── page-break pre-pass ────────────────────────────────────────────
        // For each row determine which page it lands on
        var pageBreaks = new List<int> { 0 }; // start index of each page
        float yFill = topUsed;
        for (int i = 0; i < rows.Count; i++)
        {
            float needed = rowHeights[i] + (i == rows.Count - 1 ? hdrRowH : 0); // +totals on last
            if (yFill + needed > pageH && i > pageBreaks[^1])
            {
                pageBreaks.Add(i);
                yFill = topUsed;
            }
            yFill += rowHeights[i];
        }
        int totalPages = pageBreaks.Count;

        // ── render ─────────────────────────────────────────────────────────
        void DrawPageHeader(PdfPage page, int pageNo)
        {
            var g = page.Graphics;
            float y = 0;

            g.DrawString(summary.CompanyName, fTitle, bkBlack, new RectangleF(0, y, pageW, 14f), fmtL);
            y += 14f;
            g.DrawString($"Account Statement - [{summary.AccountCode}] {summary.AccountName}", fSub, bkBlack, new RectangleF(0, y, pageW, 12f), fmtL);
            y += 12f;
            g.DrawString($"From {FmtDate(fromDate)} to {FmtDate(toDate)}", fSmall, bkBlack, new RectangleF(0, y, pageW * 0.6f, 11f), fmtL);
            g.DrawString($"Page {pageNo} of {totalPages}", fSmall, bkBlack, new RectangleF(pageW * 0.6f, y, pageW * 0.4f, 11f), fmtR);
            y += 13f;

            // summary band — always show 0.00, never "-"
            g.DrawRectangle(bkGray, new RectangleF(0, y, pageW, 18f));
            g.DrawRectangle(penBorder, new RectangleF(0, y, pageW, 18f));
            float bw = pageW / 4f;
            g.DrawString($"Opening: {FmtBal(summary.OpeningBalance)} {summary.OpeningDrCr}",  fBold, bkBlack, new RectangleF(4f,       y, bw - 4f, 18f), fmtL);
            g.DrawString($"Total Debits: {FmtAmt(summary.PeriodDebit)}",                      fBold, bkBlack, new RectangleF(bw,        y, bw,      18f), fmtL);
            g.DrawString($"Total Credits: {FmtAmt(summary.PeriodCredit)}",                    fBold, bkBlack, new RectangleF(bw * 2,    y, bw,      18f), fmtL);
            g.DrawString($"Closing: {FmtBal(summary.ClosingBalance)} {summary.ClosingDrCr}",  fBold, bkBlack, new RectangleF(bw * 3,    y, bw - 4f, 18f), fmtR);
            y += 20f;

            // column header band
            g.DrawRectangle(bkHeader, new RectangleF(0, y, pageW, hdrRowH));
            float hx = 0;
            foreach (var (hdr, i) in ch.Select((v, i) => (v, i)))
            {
                g.DrawString(hdr, fBold, bkWhite, new RectangleF(hx + 2f, y, cw[i] - 4f, hdrRowH), cr[i] ? fmtR : fmtC);
                hx += cw[i];
            }
        }

        for (int pageNo = 1; pageNo <= totalPages; pageNo++)
        {
            var page = doc.Pages.Add();
            var g    = page.Graphics;
            DrawPageHeader(page, pageNo);

            int startIdx = pageBreaks[pageNo - 1];
            int endIdx   = pageNo < totalPages ? pageBreaks[pageNo] : rows.Count;
            float y = topUsed;
            bool alt = false;

            for (int rowIdx = startIdx; rowIdx < endIdx; rowIdx++)
            {
                var r  = rows[rowIdx];
                float rh = rowHeights[rowIdx];

                g.DrawRectangle(alt ? bkAlt : bkWhite, new RectangleF(0, y, pageW, rh));
                g.DrawRectangle(penBorder,              new RectangleF(0, y, pageW, rh));

                string[] vals = {
                    r.RowNum.ToString(), r.Book, FmtDate(r.VoucherDate), r.VoucherType,
                    r.VoucherNumber.ToString(), r.ChequeNo, r.RefNo,
                    FmtAmt(r.DebitAmount), FmtAmt(r.CreditAmount),
                    r.RunningBalance.ToString("N2"), r.RunningDrCr, r.Narration
                };

                float rx = 0;
                for (int i = 0; i < vals.Length; i++)
                {
                    PdfStringFormat fmt;
                    if (i == 11)      fmt = fmtLW;           // narration: word-wrap
                    else if (cr[i])   fmt = fmtR;
                    else              fmt = fmtL;

                    float cellY = (i == 11) ? y + 2f : y;
                    float cellH = (i == 11) ? rh - 2f : rh;
                    g.DrawString(vals[i], fNormal, bkBlack, new RectangleF(rx + 2f, cellY, cw[i] - 4f, cellH), fmt);
                    rx += cw[i];
                }

                alt = !alt;
                y += rh;
            }

            // totals row on last page
            if (pageNo == totalPages)
            {
                g.DrawRectangle(bkGray,   new RectangleF(0, y, pageW, hdrRowH));
                g.DrawRectangle(penBold,  new RectangleF(0, y, pageW, hdrRowH));
                string[] tots = { "", "", "", "TOTALS", "", "", "",
                    summary.PeriodDebit.ToString("N2"), summary.PeriodCredit.ToString("N2"), "", "", "" };
                float tx = 0;
                for (int i = 0; i < tots.Length; i++)
                {
                    if (!string.IsNullOrEmpty(tots[i]))
                        g.DrawString(tots[i], fBold, bkBlack, new RectangleF(tx + 2f, y, cw[i] - 4f, hdrRowH), cr[i] ? fmtR : fmtL);
                    tx += cw[i];
                }
            }
        }

        using var ms = new MemoryStream();
        doc.Save(ms);
        string fileName = $"Account_Statement_{accountCode}_{fromDate:ddMMyyyy}_{toDate:ddMMyyyy}.pdf";
        return File(ms.ToArray(), "application/pdf", fileName);
    }
    #endregion
}
