using DigisureERP.Application.DTOs.Reports.Material;
using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DigisureERP.UI.Reports.Material
{
    /// <summary>
    /// Rate Comparative Chart – 2 columns × 2 rows per supplier.
    ///
    /// Each item occupies 3 rows:
    ///   Row A  — BN Rate  |  Disc%        (one cell per supplier, 2 sub-cols)
    ///   Row B  — Net Rate |  Value        (L1 highlight on entire supplier block)
    ///   Row C  — Last PO line (spans left section only; supplier cells blank or shaded)
    ///
    /// Supplier header block (above items):
    ///   H1 — Supplier Name  (full suppColW)
    ///   H2 — Enq No | City
    ///   H3 — Quot No | Date
    /// </summary>
    public class QuotationComparativePdfGenerator
    {
        // ── Fixed left columns ────────────────────────────────────────────────
        private static readonly (string Label, float Width)[] LeftCols =
        {
            ("Sr.",  15f),
            ("Code", 40f),
            ("Item Name", 90f),
            ("UOM",  22f),
            ("Qty",  28f),
        };
        private static float LeftW => LeftCols.Sum(c => c.Width);   // 195

        // ── Supplier sub-column split (3 cols: 40 % / 33 % / 27 %) ──────────
        private const float SubAFrac = 0.40f;   // BN Rate / Net Rate
        private const float SubBFrac = 0.33f;   // Disc%   / Value
        private const float SubCFrac = 0.27f;   // GST%    / -

        private const int   MaxSuppPerPage = 6;
        private const float PageMargin     = 16f;

        // Row heights
        private const float HdrCompanyH = 14f;
        private const float HdrTitleH   = 12f;
        private const float HdrInfoH    = 11f;
        private const float SuppNameH   = 13f;   // supplier name row
        private const float SuppInfoH   = 11f;   // enq/city and quot/date rows
        private const float ColHdrH     = 11f;   // "BN Rate / Disc%" header
        private const float DataRowH    = 11f;   // row A and row B
        private const float LastPORowH  = 10f;   // row C

        // Fonts
        private static PdfFont TitleFont  => new PdfStandardFont(PdfFontFamily.Helvetica, 9.5f, PdfFontStyle.Bold);
        private static PdfFont SubTitleF  => new PdfStandardFont(PdfFontFamily.Helvetica, 7.5f, PdfFontStyle.Bold);
        private static PdfFont InfoFont   => new PdfStandardFont(PdfFontFamily.Helvetica, 6.5f, PdfFontStyle.Bold);
        private static PdfFont HdrFont    => new PdfStandardFont(PdfFontFamily.Helvetica, 6f,   PdfFontStyle.Bold);
        private static PdfFont DataFont   => new PdfStandardFont(PdfFontFamily.Helvetica, 6f);
        private static PdfFont L1Font     => new PdfStandardFont(PdfFontFamily.Helvetica, 6f,   PdfFontStyle.Bold);
        private static PdfFont POFont     => new PdfStandardFont(PdfFontFamily.Helvetica, 5.5f);

        // Colors
        private static readonly Color PageHdrBg = Color.FromArgb(31,  73, 125);
        private static readonly Color SuppHdrBg = Color.FromArgb(0,  112, 192);
        private static readonly Color ColHdrBg  = Color.FromArgb(217, 225, 242);
        private static readonly Color LastPOBg  = Color.FromArgb(255, 242, 204);
        private static readonly Color AltRowBg  = Color.FromArgb(242, 242, 242);
        private static readonly Color L1Bg      = Color.FromArgb(197, 224, 180);
        private static readonly Color BorderClr = Color.FromArgb(160, 160, 160);
        private static readonly Color White     = Color.White;
        private static readonly Color Black     = Color.Black;
        private static readonly Color DarkBlue  = Color.FromArgb(0, 70, 127);

        private readonly string _clientName;

        public QuotationComparativePdfGenerator(string clientName)
            => _clientName = clientName;

        // ══════════════════════════════════════════════════════════════════════
        public byte[] Generate(List<QuotationComparativeReportRowDto> rows)
        {
            using var doc = new PdfDocument();
            doc.PageSettings.Orientation = PdfPageOrientation.Landscape;
            doc.PageSettings.Size        = PdfPageSize.A4;
            doc.PageSettings.Margins.All = PageMargin;

            var byIndent = rows
                .GroupBy(r => (r.IndNo, r.IndDataPeriod))
                .ToList();

            foreach (var indentGrp in byIndent)
            {
                var sample      = indentGrp.First();
                var allSuppliers = indentGrp.Select(r => r.QuotSupp!).Distinct().ToList();

                for (int offset = 0; offset < allSuppliers.Count; offset += MaxSuppPerPage)
                {
                    var pageSupps = allSuppliers.Skip(offset).Take(MaxSuppPerPage).ToList();
                    RenderPage(doc, indentGrp.ToList(), sample, pageSupps);
                }
            }

            using var ms = new MemoryStream();
            doc.Save(ms);
            return ms.ToArray();
        }

        // ══════════════════════════════════════════════════════════════════════
        private void RenderPage(
            PdfDocument doc,
            List<QuotationComparativeReportRowDto> rows,
            QuotationComparativeReportRowDto sample,
            List<string> pageSupps)
        {
            PdfPage     page  = doc.Pages.Add();
            float       pageW = page.GetClientSize().Width;
            float       pageH = page.GetClientSize().Height;
            PdfGraphics g     = page.Graphics;

            float suppColW = (pageW - LeftW) / pageSupps.Count;

            float y = DrawPageHeader(g, pageW, sample);
            y = DrawSupplierHeaderBlock(g, y, suppColW, pageSupps, rows);
            y = DrawColumnHeaders(g, y, pageW, suppColW, pageSupps.Count);
            DrawItemRows(g, y, pageH, pageW, suppColW, pageSupps, rows);
            DrawSignatureFooter(g, pageW, pageH);
        }

        // ── Company + title + indent info ─────────────────────────────────────
        private float DrawPageHeader(PdfGraphics g, float pageW, QuotationComparativeReportRowDto s)
        {
            float y = 0;
            var wb = new PdfSolidBrush(White);
            var db = new PdfSolidBrush(Black);

            // Company name band
            g.DrawRectangle(new PdfSolidBrush(PageHdrBg), new RectangleF(0, y, pageW, HdrCompanyH));
            g.DrawString(_clientName, TitleFont, wb,
                new RectangleF(4, y + 1, pageW - 8, HdrCompanyH - 2),
                CenterFmt());
            y += HdrCompanyH;

            // Title band
            g.DrawRectangle(new PdfSolidBrush(DarkBlue), new RectangleF(0, y, pageW, HdrTitleH));
            g.DrawString("Rate Comparative Chart Before Negotiation", SubTitleF, wb,
                new RectangleF(4, y + 1, pageW - 8, HdrTitleH - 2),
                CenterFmt());
            y += HdrTitleH;

            // Indent info line
            string info = $"Indent No: {s.IndNo}   Date: {s.IndDate:dd-MM-yyyy}   " +
                          $"Dept: {s.IndCostName}   Indentor: {s.IndEmpName}";
            g.DrawRectangle(new PdfSolidBrush(Color.FromArgb(240, 240, 240)), new RectangleF(0, y, pageW, HdrInfoH));
            g.DrawString(info, InfoFont, db,
                new RectangleF(3, y + 2, pageW - 6, HdrInfoH - 4));
            y += HdrInfoH + 2f;

            return y;
        }

        // ── Supplier header block: Name / Enq+City / Quot+Date ────────────────
        private float DrawSupplierHeaderBlock(
            PdfGraphics g, float y, float suppColW,
            List<string> pageSupps, List<QuotationComparativeReportRowDto> rows)
        {
            var pen  = new PdfPen(BorderClr, 0.3f);
            var wb   = new PdfSolidBrush(White);
            var db   = new PdfSolidBrush(Black);
            var cFmt = CenterFmt();
            var lFmt = LeftFmt();

            // Row H1: left label + Supplier Names
            DrawCell(g, 0,     y, LeftW, SuppNameH, ColHdrBg, pen, "Supplier →", HdrFont, db, lFmt);
            for (int i = 0; i < pageSupps.Count; i++)
            {
                var sr = rows.FirstOrDefault(r => r.QuotSupp == pageSupps[i]);
                float x = LeftW + i * suppColW;
                DrawCell(g, x, y, suppColW, SuppNameH, SuppHdrBg, pen,
                    sr?.SuppName ?? pageSupps[i], HdrFont, wb, cFmt, clip: true);
            }
            y += SuppNameH;

            // Row H2: Enq No | City | (blank)
            DrawCell(g, 0, y, LeftW, SuppInfoH, ColHdrBg, pen, "Enq.No | City", HdrFont, db, lFmt);
            for (int i = 0; i < pageSupps.Count; i++)
            {
                var sr  = rows.FirstOrDefault(r => r.QuotSupp == pageSupps[i]);
                float x = LeftW + i * suppColW;
                float wA = suppColW * SubAFrac;
                float wB = suppColW * SubBFrac;
                float wC = suppColW * SubCFrac;
                string enq  = sr?.QuotEnqNo.HasValue == true ? sr!.QuotEnqNo!.Value.ToString() : "-";
                string city = sr?.SuppCity ?? "-";
                DrawCell(g, x,          y, wA, SuppInfoH, ColHdrBg, pen, enq,  DataFont, db, cFmt);
                DrawCell(g, x + wA,     y, wB, SuppInfoH, ColHdrBg, pen, city, DataFont, db, cFmt, clip: true);
                DrawCell(g, x + wA + wB,y, wC, SuppInfoH, ColHdrBg, pen, "",   DataFont, db, cFmt);
            }
            y += SuppInfoH;

            // Row H3: Quot No | Quot Date | (blank)
            DrawCell(g, 0, y, LeftW, SuppInfoH, ColHdrBg, pen, "Quot.No | Date", HdrFont, db, lFmt);
            for (int i = 0; i < pageSupps.Count; i++)
            {
                var sr  = rows.FirstOrDefault(r => r.QuotSupp == pageSupps[i]);
                float x = LeftW + i * suppColW;
                float wA = suppColW * SubAFrac;
                float wB = suppColW * SubBFrac;
                float wC = suppColW * SubCFrac;
                string qno  = sr?.QuotNo ?? "-";
                string qdte = sr?.QuotDate.HasValue == true ? sr!.QuotDate!.Value.ToString("dd-MM-yy") : "-";
                DrawCell(g, x,           y, wA, SuppInfoH, ColHdrBg, pen, qno,  DataFont, db, cFmt);
                DrawCell(g, x + wA,      y, wB, SuppInfoH, ColHdrBg, pen, qdte, DataFont, db, cFmt);
                DrawCell(g, x + wA + wB, y, wC, SuppInfoH, ColHdrBg, pen, "",   DataFont, db, cFmt);
            }
            y += SuppInfoH;

            return y;
        }

        // ── Column header row (BN Rate / Net Rate  |  Disc% / Value) ─────────
        private float DrawColumnHeaders(
            PdfGraphics g, float y, float pageW, float suppColW, int suppCount)
        {
            var pen  = new PdfPen(BorderClr, 0.3f);
            var db   = new PdfSolidBrush(Black);
            var cFmt = CenterFmt();

            // Left fixed headers
            float x = 0;
            foreach (var (lbl, w) in LeftCols)
            {
                DrawCell(g, x, y, w, ColHdrH, ColHdrBg, pen, lbl, HdrFont, db, cFmt);
                x += w;
            }

            // Per-supplier: 3 header cells — BN Rate | Disc% | GST%
            for (int s = 0; s < suppCount; s++)
            {
                float sx = LeftW + s * suppColW;
                float wA = suppColW * SubAFrac;
                float wB = suppColW * SubBFrac;
                float wC = suppColW * SubCFrac;
                DrawCell(g, sx,           y, wA, ColHdrH, ColHdrBg, pen, "BN Rate", HdrFont, db, cFmt);
                DrawCell(g, sx + wA,      y, wB, ColHdrH, ColHdrBg, pen, "Disc%",   HdrFont, db, cFmt);
                DrawCell(g, sx + wA + wB, y, wC, ColHdrH, ColHdrBg, pen, "GST%",    HdrFont, db, cFmt);
            }
            y += ColHdrH;

            // Second header sub-row — Net Rate | Value | -
            x = 0;
            g.DrawRectangle(new PdfSolidBrush(ColHdrBg), new RectangleF(x, y, LeftW, ColHdrH));
            g.DrawRectangle(pen, new RectangleF(x, y, LeftW, ColHdrH));
            g.DrawString("(Net Rate / Value)", HdrFont, db,
                new RectangleF(x + 2, y + 2, LeftW - 4, ColHdrH - 4), LeftFmt());

            for (int s = 0; s < suppCount; s++)
            {
                float sx = LeftW + s * suppColW;
                float wA = suppColW * SubAFrac;
                float wB = suppColW * SubBFrac;
                float wC = suppColW * SubCFrac;
                DrawCell(g, sx,           y, wA, ColHdrH, ColHdrBg, pen, "Net Rate", HdrFont, db, cFmt);
                DrawCell(g, sx + wA,      y, wB, ColHdrH, ColHdrBg, pen, "Value",    HdrFont, db, cFmt);
                DrawCell(g, sx + wA + wB, y, wC, ColHdrH, ColHdrBg, pen, "-",        HdrFont, db, cFmt);
            }
            y += ColHdrH;

            return y;
        }

        // ── Item data rows ────────────────────────────────────────────────────
        private void DrawItemRows(
            PdfGraphics g, float y, float pageH, float pageW,
            float suppColW, List<string> pageSupps,
            List<QuotationComparativeReportRowDto> rows)
        {
            var pen    = new PdfPen(BorderClr, 0.3f);
            var db     = new PdfSolidBrush(Black);
            var rFmt   = RightFmt();
            var cFmt   = CenterFmt();
            var lFmt   = LeftFmt();

            var items = rows
                .GroupBy(r => (r.ItemSrNo, r.ItemCode))
                .OrderBy(ig => ig.Key.ItemSrNo)
                .ThenBy(ig => ig.Key.ItemCode)
                .ToList();

            int srNo = 1;
            float itemBlockH = DataRowH * 2 + LastPORowH;

            foreach (var itemGrp in items)
            {
                if (y + itemBlockH > pageH - 36f) break;

                var smp = itemGrp.First();

                // Find L1 supplier (lowest QuotRate among page suppliers)
                string? l1Supp = pageSupps
                    .Where(s => itemGrp.Any(r => r.QuotSupp == s && r.QuotRate.HasValue))
                    .OrderBy(s => itemGrp.Where(r => r.QuotSupp == s)
                                         .Min(r => r.QuotRate ?? decimal.MaxValue))
                    .FirstOrDefault();

                bool altRow = srNo % 2 == 0;
                Color rowBg = altRow ? AltRowBg : White;

                // ── Left fixed cells (span rows A+B, 2×DataRowH) ──────────────
                string[] leftVals = { srNo.ToString(), smp.ItemCode ?? "", smp.ItemName ?? "", smp.ItemUOM ?? "", Fmt(smp.ItemQty) };
                float spanH = DataRowH * 2;
                float lx = 0;
                for (int i = 0; i < LeftCols.Length; i++)
                {
                    float w = LeftCols[i].Width;
                    DrawCell(g, lx, y, w, spanH, rowBg, pen, leftVals[i], DataFont, db,
                        i == 0 ? cFmt : (i >= 3 ? rFmt : lFmt), clip: true);
                    lx += w;
                }

                // ── Rows A and B per supplier ─────────────────────────────────
                for (int si = 0; si < pageSupps.Count; si++)
                {
                    var suppCode = pageSupps[si];
                    var qRow     = itemGrp.FirstOrDefault(r => r.QuotSupp == suppCode);
                    bool isL1    = suppCode == l1Supp && qRow?.QuotRate.HasValue == true;

                    float sx  = LeftW + si * suppColW;
                    float wA  = suppColW * SubAFrac;
                    float wB  = suppColW * SubBFrac;
                    float wC  = suppColW * SubCFrac;
                    Color bg  = isL1 ? L1Bg : rowBg;

                    decimal? value = qRow?.QuotRate.HasValue == true && smp.ItemQty.HasValue
                        ? qRow!.QuotRate!.Value * smp.ItemQty!.Value : null;

                    string bnRate  = qRow?.QuotARate.HasValue  == true ? qRow!.QuotARate!.Value.ToString("N2") : "-";
                    string disc    = qRow?.QuotDisc.HasValue   == true && qRow!.QuotDisc!.Value != 0
                                         ? qRow!.QuotDisc!.Value.ToString("N2") : "-";
                    string netRate = qRow?.QuotRate.HasValue   == true ? qRow!.QuotRate!.Value.ToString("N2")  : "-";
                    string valStr  = value.HasValue ? CompactVal(value.Value) : "-";
                    string gstRate = qRow?.QuotGSTRate.HasValue == true
                                         ? qRow!.QuotGSTRate!.Value.ToString("N2") + "%" : "-";

                    // Row A: BN Rate | Disc% | GST%
                    DrawCell(g, sx,           y, wA, DataRowH, bg, pen, bnRate,  DataFont, db, rFmt);
                    DrawCell(g, sx + wA,      y, wB, DataRowH, bg, pen, disc,    DataFont, db, rFmt);
                    DrawCell(g, sx + wA + wB, y, wC, DataRowH, bg, pen, gstRate, DataFont, db, rFmt);

                    // Row B: Net Rate | Value | (blank)
                    var vFont = isL1 ? L1Font : DataFont;
                    DrawCell(g, sx,           y + DataRowH, wA, DataRowH, bg, pen, netRate, vFont,    db, rFmt);
                    DrawCell(g, sx + wA,      y + DataRowH, wB, DataRowH, bg, pen, valStr,  vFont,    db, rFmt);
                    DrawCell(g, sx + wA + wB, y + DataRowH, wC, DataRowH, bg, pen, "",      DataFont, db, rFmt);

                    // L1 badge text in Row B SubB cell
                    if (isL1)
                    {
                        g.DrawString("L1", L1Font, new PdfSolidBrush(Color.FromArgb(0, 100, 0)),
                            new RectangleF(sx + wA + 1, y + DataRowH + 1, wB - 2, DataRowH - 2),
                            new PdfStringFormat { Alignment = PdfTextAlignment.Left, LineLimit = true });
                    }
                }
                y += DataRowH * 2;

                // ── Row C: Last PO info ───────────────────────────────────────
                string lastPO = smp.LastPONo.HasValue
                    ? $"Last PO: {smp.LastPONo}  |  {smp.LastPODate:dd-MM-yyyy}  |  {smp.LastPOSuppName}"
                    : "Last PO: N/A";

                // Left cells merged for Last PO text
                g.DrawRectangle(new PdfSolidBrush(LastPOBg), new RectangleF(0, y, pageW, LastPORowH));
                g.DrawRectangle(pen, new RectangleF(0, y, LeftW, LastPORowH));
                g.DrawString(lastPO, POFont, db,
                    new RectangleF(3, y + 1, LeftW - 4, LastPORowH - 2), lFmt);

                // Supplier cells for last PO row (shaded, no content)
                for (int si = 0; si < pageSupps.Count; si++)
                {
                    float sx = LeftW + si * suppColW;
                    g.DrawRectangle(pen, new RectangleF(sx, y, suppColW, LastPORowH));
                }
                y += LastPORowH;

                srNo++;
            }
        }

        // ── Signature footer ──────────────────────────────────────────────────
        private void DrawSignatureFooter(PdfGraphics g, float pageW, float pageH)
        {
            float y = pageH - 30f;
            g.DrawLine(new PdfPen(Black, 0.5f), 0, y, pageW, y);
            y += 3f;

            string[] signers = { "HOD (Store)", "Indenting HOD", "G.M. (Engg./Prod.)", "G.M. (Commercial)", "C.G.M." };
            float slotW = pageW / signers.Length;
            var sigPen  = new PdfPen(Color.FromArgb(100, 100, 100), 0.4f);

            for (int i = 0; i < signers.Length; i++)
            {
                float x = i * slotW;
                g.DrawLine(sigPen, x + 6, y + 14, x + slotW - 6, y + 14);
                g.DrawString(signers[i], DataFont, new PdfSolidBrush(Black),
                    new RectangleF(x, y + 16, slotW, 10), CenterFmt());
            }
        }

        // ── Cell helper ───────────────────────────────────────────────────────
        private static void DrawCell(
            PdfGraphics g,
            float x, float y, float w, float h,
            Color bg, PdfPen border,
            string text, PdfFont font, PdfBrush brush,
            PdfStringFormat fmt,
            bool clip = false)
        {
            g.DrawRectangle(new PdfSolidBrush(bg), new RectangleF(x, y, w, h));
            g.DrawRectangle(border, new RectangleF(x, y, w, h));
            if (!string.IsNullOrEmpty(text))
            {
                float pad = 1.5f;
                var rect = new RectangleF(x + pad, y + pad, w - pad * 2, h - pad * 2);
                if (clip)
                {
                    g.Save();
                    g.SetClip(rect);
                    g.DrawString(text, font, brush, rect, fmt);
                    g.Restore();
                }
                else
                {
                    g.DrawString(text, font, brush, rect, fmt);
                }
            }
        }

        // ── Format helpers ────────────────────────────────────────────────────
        private static string Fmt(decimal? v) => v.HasValue ? v.Value.ToString("N2") : "-";
        private static string CompactVal(decimal v)
        {
            if (v >= 100_000) return (v / 100_000m).ToString("N2") + "L";
            if (v >= 10_000)  return v.ToString("N0");
            return v.ToString("N2");
        }
        private static PdfStringFormat CenterFmt() =>
            new PdfStringFormat { Alignment = PdfTextAlignment.Center, LineLimit = true };
        private static PdfStringFormat RightFmt() =>
            new PdfStringFormat { Alignment = PdfTextAlignment.Right, LineLimit = true };
        private static PdfStringFormat LeftFmt() =>
            new PdfStringFormat { Alignment = PdfTextAlignment.Left, LineLimit = true };
    }
}
