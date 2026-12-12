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
[Route("finance/reports/trialbalance/[action]")]
public class TrialBalanceController : Controller
{
    private readonly FinanceApiClient _api;
    public TrialBalanceController(FinanceApiClient api) => _api = api;

    #region Index
    public IActionResult Index()
    {
        ViewData["Title"] = "GL Trial Balance";
        return View("~/Views/finance/reports/trialbalance/Index.cshtml");
    }
    #endregion

    #region GetData
    [HttpGet]
    public async Task<IActionResult> GetData(DateTime fromDate, DateTime toDate, bool showZeroBalances = true)
    {
        try
        {
            var result = await _api.GetTrialBalanceAsync(fromDate, toDate, showZeroBalances);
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
    public async Task<IActionResult> ExportPdf(DateTime fromDate, DateTime toDate, bool showZeroBalances = true)
    {
        var result = await _api.GetTrialBalanceAsync(fromDate, toDate, showZeroBalances);
        if (!result.Success || result.Data == null)
            return Content(result.Message ?? "No data.");

        var summary = result.Summary;
        var flat    = result.Data.OrderBy(r => r.DisplayOrder).ToList();

        using var doc = new PdfDocument();
        doc.PageSettings.Size        = PdfPageSize.A4;
        doc.PageSettings.Orientation = PdfPageOrientation.Landscape;
        doc.PageSettings.Margins.All = 20f;

        var fTitle  = new PdfStandardFont(PdfFontFamily.Helvetica, 11f, PdfFontStyle.Bold);
        var fSub    = new PdfStandardFont(PdfFontFamily.Helvetica,  9f, PdfFontStyle.Regular);
        var fBold   = new PdfStandardFont(PdfFontFamily.Helvetica,  8f, PdfFontStyle.Bold);
        var fNormal = new PdfStandardFont(PdfFontFamily.Helvetica,  8f, PdfFontStyle.Regular);

        var bBlack    = new PdfSolidBrush(new PdfColor(0, 0, 0));
        var bHeaderBg = new PdfSolidBrush(new PdfColor(30, 41, 59));
        var bHeaderFg = new PdfSolidBrush(new PdfColor(255, 255, 255));
        var bAltRow   = new PdfSolidBrush(new PdfColor(248, 249, 250));
        var bGroupL0  = new PdfSolidBrush(new PdfColor(224, 231, 255));
        var bGroupL1  = new PdfSolidBrush(new PdfColor(241, 245, 249));
        var bTotalBg  = new PdfSolidBrush(new PdfColor(203, 213, 225));
        var penLight  = new PdfPen(new PdfColor(200, 200, 200), 0.3f);
        var penBlack  = new PdfPen(new PdfColor(0, 0, 0), 0.5f);

        const float pageW = 801.89f;
        const float pageH = 555.28f;
        const float rowH  = 16f;
        const float hdrH  = 18f;

        // column widths: Name, Code, Type, Op Dr, Op Cr, Tx Dr, Tx Cr, Cl Dr, Cl Cr
        float cName = 200f;
        float cCode =  80f;
        float cType =  32f;
        float cNum  = (pageW - cName - cCode - cType) / 6f;
        float[] cw  = { cName, cCode, cType, cNum, cNum, cNum, cNum, cNum, cNum };
        string[] ch = { "Account / Group Name", "Code", "Type",
                        "Opening Dr (Rs.)", "Opening Cr (Rs.)",
                        "Debit Tx (Rs.)", "Credit Tx (Rs.)",
                        "Closing Dr (Rs.)", "Closing Cr (Rs.)" };

        string Fmt(decimal v) => v.ToString("N2");

        var fmtCenter = new PdfStringFormat(PdfTextAlignment.Center, PdfVerticalAlignment.Middle);
        var fmtLeft   = new PdfStringFormat(PdfTextAlignment.Left,   PdfVerticalAlignment.Middle);
        var fmtRight  = new PdfStringFormat(PdfTextAlignment.Right,  PdfVerticalAlignment.Middle);

        const float topUsed = 14f + 13f + 13f + 10f + hdrH;

        // page-break pre-pass
        var pageBreaks = new List<int> { 0 };
        float yFill = topUsed;
        for (int i = 0; i < flat.Count; i++)
        {
            float needed = rowH + (i == flat.Count - 1 ? rowH : 0);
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
            float y = 0f;

            g.DrawString(summary.CompanyName, fTitle, bBlack,
                new RectangleF(0, y, pageW, 14f), new PdfStringFormat(PdfTextAlignment.Center));
            y += 14f;

            g.DrawString("General Ledger Trial Balance", fSub, bBlack,
                new RectangleF(0, y, pageW, 13f), new PdfStringFormat(PdfTextAlignment.Center));
            y += 13f;

            string sub2 = $"FY: {summary.FinancialYear}   |   {fromDate:dd-MMM-yyyy} to {toDate:dd-MMM-yyyy}";
            if (totalPages > 1) sub2 += $"   |   Page {pageNum} of {totalPages}";
            g.DrawString(sub2, fSub, bBlack,
                new RectangleF(0, y, pageW, 13f), new PdfStringFormat(PdfTextAlignment.Center));
            y += 13f + 10f;

            g.DrawRectangle(bHeaderBg, new RectangleF(0, y, pageW, hdrH));
            float x = 0f;
            foreach (var (w, h) in cw.Zip(ch))
            {
                g.DrawString(h, fBold, bHeaderFg, new RectangleF(x + 2f, y, w - 4f, hdrH), fmtCenter);
                x += w;
            }
        }

        void DrawDataRow(PdfGraphics g, float y, int idx, Finance_TrialBalanceItemDto row)
        {
            PdfSolidBrush bg;
            PdfFont font;
            if (row.IsGroup)
            {
                bg   = row.Level == 0 ? bGroupL0 : bGroupL1;
                font = fBold;
            }
            else
            {
                bg   = idx % 2 == 1 ? bAltRow : new PdfSolidBrush(new PdfColor(255, 255, 255));
                font = fNormal;
            }
            g.DrawRectangle(bg,       new RectangleF(0,  y, pageW, rowH));
            g.DrawRectangle(penLight, new RectangleF(0,  y, pageW, rowH));

            float x      = 0f;
            string indent = new string(' ', row.Level * 3);
            g.DrawString(indent + row.Name, font, bBlack, new RectangleF(x + 2f, y, cw[0] - 4f, rowH), fmtLeft); x += cw[0];
            g.DrawString(row.Code,          font, bBlack, new RectangleF(x + 2f, y, cw[1] - 4f, rowH), fmtLeft); x += cw[1];
            g.DrawString(row.StatementType, font, bBlack, new RectangleF(x + 2f, y, cw[2] - 4f, rowH), fmtCenter); x += cw[2];
            g.DrawString(Fmt(row.OpeningDr), font, bBlack, new RectangleF(x + 2f, y, cw[3] - 4f, rowH), fmtRight); x += cw[3];
            g.DrawString(Fmt(row.OpeningCr), font, bBlack, new RectangleF(x + 2f, y, cw[4] - 4f, rowH), fmtRight); x += cw[4];
            g.DrawString(Fmt(row.TxDr),      font, bBlack, new RectangleF(x + 2f, y, cw[5] - 4f, rowH), fmtRight); x += cw[5];
            g.DrawString(Fmt(row.TxCr),      font, bBlack, new RectangleF(x + 2f, y, cw[6] - 4f, rowH), fmtRight); x += cw[6];
            g.DrawString(Fmt(row.ClosingDr), font, bBlack, new RectangleF(x + 2f, y, cw[7] - 4f, rowH), fmtRight); x += cw[7];
            g.DrawString(Fmt(row.ClosingCr), font, bBlack, new RectangleF(x + 2f, y, cw[8] - 4f, rowH), fmtRight);
        }

        void DrawTotalsRow(PdfGraphics g, float y)
        {
            g.DrawRectangle(bTotalBg, new RectangleF(0, y, pageW, rowH));
            g.DrawRectangle(penBlack, new RectangleF(0, y, pageW, rowH));
            float x = 0f;
            g.DrawString("GRAND TOTAL", fBold, bBlack,
                new RectangleF(x + 2f, y, cw[0] + cw[1] + cw[2] - 4f, rowH), fmtLeft);
            x += cw[0] + cw[1] + cw[2];
            g.DrawString(Fmt(summary.TotalOpeningDr), fBold, bBlack, new RectangleF(x + 2f, y, cw[3] - 4f, rowH), fmtRight); x += cw[3];
            g.DrawString(Fmt(summary.TotalOpeningCr), fBold, bBlack, new RectangleF(x + 2f, y, cw[4] - 4f, rowH), fmtRight); x += cw[4];
            g.DrawString(Fmt(summary.TotalTxDr),      fBold, bBlack, new RectangleF(x + 2f, y, cw[5] - 4f, rowH), fmtRight); x += cw[5];
            g.DrawString(Fmt(summary.TotalTxCr),      fBold, bBlack, new RectangleF(x + 2f, y, cw[6] - 4f, rowH), fmtRight); x += cw[6];
            g.DrawString(Fmt(summary.TotalClosingDr), fBold, bBlack, new RectangleF(x + 2f, y, cw[7] - 4f, rowH), fmtRight); x += cw[7];
            g.DrawString(Fmt(summary.TotalClosingCr), fBold, bBlack, new RectangleF(x + 2f, y, cw[8] - 4f, rowH), fmtRight);
        }

        // render pages
        PdfPage? currentPage = null;
        PdfGraphics? g2 = null;
        float yPos = 0f;

        for (int i = 0; i < flat.Count; i++)
        {
            if (pageBreaks.Contains(i))
            {
                int pn = pageBreaks.IndexOf(i) + 1;
                currentPage = doc.Pages.Add();
                g2 = currentPage.Graphics;
                DrawPageHeader(currentPage, pn);
                yPos = topUsed;
            }

            DrawDataRow(g2!, yPos, i, flat[i]);
            yPos += rowH;

            if (i == flat.Count - 1)
                DrawTotalsRow(g2!, yPos);
        }

        if (flat.Count == 0)
        {
            var pg = doc.Pages.Add();
            DrawPageHeader(pg, 1);
            pg.Graphics.DrawString("No data found for the selected criteria.",
                fNormal, bBlack, new RectangleF(0, topUsed + 10f, pageW, 20f),
                new PdfStringFormat(PdfTextAlignment.Center));
        }

        using var ms = new MemoryStream();
        doc.Save(ms);
        string fileName = $"GL_Trial_Balance_{fromDate:ddMMyyyy}_{toDate:ddMMyyyy}.pdf";
        return File(ms.ToArray(), "application/pdf", fileName);
    }
    #endregion
}
