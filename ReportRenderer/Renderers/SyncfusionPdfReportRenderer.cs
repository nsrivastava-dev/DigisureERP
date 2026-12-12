
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Grid;
using Syncfusion.Drawing;
using System.Data;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System;
using DigisureERP.ReportRenderer;

namespace DigisureERP.ReportRenderer.Renderers
{
    public class SyncfusionPdfReportRenderer : IPdfReportRenderer
    {
        private const float HeaderRowHeight = 18f;

        public byte[] Generate(
            DataTable data,
            ReportDefinition def,
            string dateFromTill,
            Action<int, string>? progressCallback = null)
        {
            def.Validate();

            using (PdfDocument document = new PdfDocument())
            {
                progressCallback?.Invoke(5, "Initializing PDF document...");

                document.PageSettings.Orientation = PdfPageOrientation.Landscape;
                document.PageSettings.Margins.All = 20;

                PdfPage page = document.Pages.Add();
                PdfGraphics graphics = page.Graphics;

                float y = 0;

                progressCallback?.Invoke(10, "Rendering PDF header...");
                y = DrawTopHeader(graphics, def, dateFromTill);

                var logicalColumns = def.GetLogicalColumns();
                var columnMap      = def.BuildColumnMap();

                float availableWidth = page.GetClientSize().Width;

                progressCallback?.Invoke(15, "Calculating PDF layout...");
                float scaleFactor = CalculateScaleFactor(
                    availableWidth,
                    logicalColumns);

                progressCallback?.Invoke(20, "Rendering column headers...");
                y = DrawGenericHeader(graphics, def, logicalColumns, columnMap, y, scaleFactor);

                Dictionary<(int, int), decimal> grandTotals;
                int recordCount;

                if (def.GroupBy != null && def.GroupBy.Count > 0 && data.Rows.Count > 0)
                {
                    var grp = def.GroupBy.First();

                    data = data.AsEnumerable()
                        .OrderBy(r => grp.KeySelector(r))
                        .CopyToDataTable();
                }

                progressCallback?.Invoke(25, "Preparing PDF grid...");

                PdfGrid grid = BuildDataGrid(
                    data,
                    def,
                    logicalColumns,
                    columnMap,
                    scaleFactor,
                    out grandTotals,
                    out recordCount,
                    progressCallback);

                progressCallback?.Invoke(92, "Drawing PDF content...");
                var layoutResult = grid.Draw(
                    page,
                    new RectangleF(0, y, page.GetClientSize().Width, 0),
                    new PdfGridLayoutFormat
                    {
                        Layout = PdfLayoutType.Paginate
                    });

                y = layoutResult.Bounds.Bottom + 10;

                if (def.PageSettings.ShowGrandTotal)
                {
                    progressCallback?.Invoke(95, "Rendering grand total...");
                    PdfPage lastPage = layoutResult.Page;
                    PdfGraphics lastGraphics = lastPage.Graphics;

                    y = layoutResult.Bounds.Bottom + 10;

                    y = DrawGrandTotal(
                        lastGraphics,
                        def,
                        logicalColumns,
                        grandTotals,
                        y,
                        scaleFactor);
                }

                if (def.PageSettings.ShowRecordCount)
                {
                    progressCallback?.Invoke(97, "Rendering record count...");
                    PdfPage lastPage = layoutResult.Page;
                    PdfGraphics lastGraphics = lastPage.Graphics;
                    y = DrawRecordCount(lastGraphics, def, recordCount, y, lastPage.GetClientSize().Width);
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    progressCallback?.Invoke(99, "Saving PDF...");
                    document.Save(ms);
                    progressCallback?.Invoke(100, "PDF report ready");
                    return ms.ToArray();
                }
            }
        }

        #region TOP HEADER

        private float DrawTopHeader(PdfGraphics graphics, ReportDefinition def, string dateFromTill)
        {
            float y = 0;
            float width = graphics.ClientSize.Width;

            PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 14, PdfFontStyle.Bold);

            foreach (var h in def.Headers)
            {
                graphics.DrawString(
                    h.Text,
                    font,
                    PdfBrushes.Black,
                    new RectangleF(0, y, width, 22),
                    new PdfStringFormat(PdfTextAlignment.Center));

                y += 22;
            }

            if (!string.IsNullOrEmpty(dateFromTill))
            {
                graphics.DrawString(
                    dateFromTill,
                    font,
                    PdfBrushes.Black,
                    new RectangleF(0, y, width, 22),
                    new PdfStringFormat(PdfTextAlignment.Center));

                y += 22;
            }

            graphics.DrawLine(PdfPens.Black, 0, y + 5, width, y + 5);

            return y + 12;
        }

        #endregion

        #region GENERIC MULTI-LEVEL HEADER

        private float DrawGenericHeader(
            PdfGraphics graphics,
            ReportDefinition def,
            List<ReportColumn> logicalColumns,
            Dictionary<(int Serial, int Line), ReportColumn> columnMap,
            float startY,
            float scaleFactor)
        {
            Syncfusion.Pdf.Graphics.PdfFont font =
                new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Bold);

            float y = startY;
            int totalCols = logicalColumns.Count;

            int maxHeaderLines = logicalColumns
                .Where(c => c.MultiLineHeader != null)
                .SelectMany(c => c.MultiLineHeader!.HeaderTexts)
                .Select(h => h.LineNumber)
                .DefaultIfEmpty(0)
                .Max();

            for (int lineNo = 1; lineNo <= maxHeaderLines; lineNo++)
            {
                float x = 0;

                for (int i = 0; i < totalCols; i++)
                {
                    var col = logicalColumns[i];

                    string text = "";
                    int span = 1;

                    if (col.MultiLineHeader != null)
                    {
                        var headerText = col.MultiLineHeader!.HeaderTexts
                            .FirstOrDefault(h => h.LineNumber == lineNo);

                        if (headerText != null)
                        {
                            text = headerText.Text ?? "";
                            span = headerText.MergeColumnCount;
                        }
                    }

                    span = Math.Max(1, Math.Min(span, totalCols - i));

                    float cellWidth = 0;
                    for (int s = 0; s < span; s++)
                        cellWidth += logicalColumns[i + s].Width * scaleFactor;

                    graphics.DrawRectangle(PdfPens.Black, x, y, cellWidth, HeaderRowHeight);

                    graphics.DrawString(
                        text,
                        font,
                        PdfBrushes.Black,
                        new RectangleF(x, y, cellWidth, HeaderRowHeight),
                        new PdfStringFormat(
                            PdfTextAlignment.Center,
                            PdfVerticalAlignment.Middle));

                    x += cellWidth;
                    i += span - 1;
                }

                y += HeaderRowHeight;
            }

            for (int detailLine = 1; detailLine <= def.DetailLinesPerRecord; detailLine++)
            {
                float fx = 0;

                foreach (var logicalCol in logicalColumns)
                {
                    float width = logicalCol.Width * scaleFactor;

                    columnMap.TryGetValue((logicalCol.ColumnSerial, detailLine), out var colDef);
                    string headerText = colDef?.Header ?? "";

                    graphics.DrawRectangle(PdfPens.Black, fx, y, width, HeaderRowHeight);

                    graphics.DrawString(
                        headerText,
                        font,
                        PdfBrushes.Black,
                        new RectangleF(fx, y, width, HeaderRowHeight),
                        new PdfStringFormat(
                            PdfTextAlignment.Center,
                            PdfVerticalAlignment.Middle));

                    fx += width;
                }

                y += HeaderRowHeight;
            }

            return y;
        }

        #endregion

        #region DATA GRID

        private PdfGrid BuildDataGrid(
            DataTable data,
            ReportDefinition def,
            List<ReportColumn> logicalColumns,
            Dictionary<(int Serial, int Line), ReportColumn> columnMap,
            float scaleFactor,
            out Dictionary<(int, int), decimal> grandTotals,
            out int recordCount,
            Action<int, string>? progressCallback)
        {
            PdfGrid grid = new PdfGrid();

            int colCount = logicalColumns.Count;
            recordCount = 0;

            grandTotals = InitTotals(def);

            grid.Columns.Add(colCount);

            for (int i = 0; i < colCount; i++)
                grid.Columns[i].Width = logicalColumns[i].Width * scaleFactor;

            grid.Headers.Clear();

            var rows = data.AsEnumerable().ToList();

            if (def.GroupBy == null || def.GroupBy.Count == 0)
            {
                var groupTotals = InitTotals(def);

                RenderDetailRows(
                    grid,
                    rows,
                    def,
                    logicalColumns,
                    columnMap,
                    grandTotals,
                    groupTotals,
                    ref recordCount,
                    progressCallback,
                    25,
                    90);

                return grid;
            }

            RenderGroups(
                grid,
                rows,
                def,
                logicalColumns,
                columnMap,
                def.GroupBy,
                0,
                grandTotals,
                ref recordCount,
                progressCallback,
                rows.Count,
                25,
                90);

            return grid;
        }

        #endregion

        #region ALIGNMENT

        private void ApplyAlignment(PdfGridCell cell, DigisureERP.ReportRenderer.TextAlign align)
        {
            if (align == DigisureERP.ReportRenderer.TextAlign.Right)
                cell.StringFormat = new PdfStringFormat(PdfTextAlignment.Right);
            else if (align == DigisureERP.ReportRenderer.TextAlign.Center)
                cell.StringFormat = new PdfStringFormat(PdfTextAlignment.Center);
            else
                cell.StringFormat = new PdfStringFormat(PdfTextAlignment.Left);
        }

        #endregion

        private Dictionary<(int serial, int line), decimal> InitTotals(ReportDefinition def)
        {
            var totals = new Dictionary<(int, int), decimal>();

            foreach (var col in def.Columns.Where(c => c.IsTotalColumn))
            {
                totals[(col.ColumnSerial, col.DetailLineNumber)] = 0m;
            }

            return totals;
        }

        private void AddGroupTotalRow(
            PdfGrid grid,
            List<ReportColumn> logicalColumns,
            Dictionary<(int, int), decimal> totals,
            ReportDefinition def,
            string groupName)
        {
            int colCount = logicalColumns.Count;

            for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
            {
                PdfGridRow row = grid.Rows.Add();

                for (int i = 0; i < colCount; i++)
                {
                    var col = logicalColumns[i];

                    string text = "";

                    if (i == 0 && lineNo == 1)
                        text = $"{groupName} Total";

                    var key = (col.ColumnSerial, lineNo);

                    if (totals.ContainsKey(key))
                        text = totals[key].ToString(col.Format ?? "0.00");

                    row.Cells[i].Value = text;

                    row.Cells[i].Style.Font =
                        new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Bold);

                    ApplyAlignment(row.Cells[i], col.Align);
                }
            }
        }

        private void RenderGroups(
            PdfGrid grid,
            List<DataRow> rows,
            ReportDefinition def,
            List<ReportColumn> logicalColumns,
            Dictionary<(int Serial, int Line), ReportColumn> columnMap,
            List<GroupDefinition> groups,
            int level,
            Dictionary<(int, int), decimal> grandTotals,
            ref int recordCount,
            Action<int, string>? progressCallback,
            int totalRows,
            int startPercent,
            int endPercent)
        {
            var group = groups[level];
            var grouped = rows.GroupBy(r => group.KeySelector(r));

            foreach (var g in grouped)
            {
                PdfGridRow headerRow = grid.Rows.Add();

                headerRow.Cells[0].Value = $"{group.GroupName} : {g.Key}";
                headerRow.Cells[0].ColumnSpan = logicalColumns.Count;

                headerRow.Style.Font =
                    new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Bold);

                headerRow.Style.BackgroundBrush = PdfBrushes.LightGray;

                var groupTotals = InitTotals(def);

                if (level == groups.Count - 1)
                {
                    RenderDetailRows(
                        grid,
                        g.ToList(),
                        def,
                        logicalColumns,
                        columnMap,
                        grandTotals,
                        groupTotals,
                        ref recordCount,
                        progressCallback,
                        startPercent,
                        endPercent,
                        totalRows);
                }
                else
                {
                    RenderGroups(
                        grid,
                        g.ToList(),
                        def,
                        logicalColumns,
                        columnMap,
                        groups,
                        level + 1,
                        grandTotals,
                        ref recordCount,
                        progressCallback,
                        totalRows,
                        startPercent,
                        endPercent);

                    foreach (var dr in g)
                    {
                        for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
                        {
                            foreach (var col in logicalColumns)
                            {
                                if (!columnMap.TryGetValue((col.ColumnSerial, lineNo), out var colDef)
                                    || !colDef.IsTotalColumn)
                                    continue;

                                string? value = colDef.ValueSelector(dr)?.ToString();

                                if (decimal.TryParse(value, out decimal d))
                                {
                                    var key = (col.ColumnSerial, lineNo);

                                    if (groupTotals.ContainsKey(key))
                                        groupTotals[key] += d;
                                }
                            }
                        }
                    }
                }

                if (def.PageSettings.ShowGroupTotal)
                {
                    AddGroupTotalRow(
                        grid,
                        logicalColumns,
                        groupTotals,
                        def,
                        group.GroupName);
                }
            }
        }

        private void RenderDetailRows(
            PdfGrid grid,
            List<DataRow> rows,
            ReportDefinition def,
            List<ReportColumn> logicalColumns,
            Dictionary<(int Serial, int Line), ReportColumn> columnMap,
            Dictionary<(int, int), decimal> grandTotals,
            Dictionary<(int, int), decimal> groupTotals,
            ref int recordCount,
            Action<int, string>? progressCallback,
            int startPercent,
            int endPercent,
            int totalRowsGlobal = 0)
        {
            int colCount = logicalColumns.Count;

            int totalRows = totalRowsGlobal > 0 ? totalRowsGlobal : rows.Count;

            foreach (var dr in rows)
            {
                recordCount++;

                for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
                {
                    PdfGridRow row = grid.Rows.Add();

                    for (int i = 0; i < colCount; i++)
                    {
                        columnMap.TryGetValue((logicalColumns[i].ColumnSerial, lineNo), out var colDef);
                        string? value = colDef?.ValueSelector(dr)?.ToString() ?? "";

                        row.Cells[i].Value = value ?? "";

                        ApplyAlignment(row.Cells[i], logicalColumns[i].Align);

                        if (colDef != null &&
                            colDef.IsTotalColumn &&
                            decimal.TryParse(value, out decimal d))
                        {
                            var key = (colDef.ColumnSerial, lineNo);

                            if (grandTotals.ContainsKey(key))
                                grandTotals[key] += d;

                            if (groupTotals.ContainsKey(key))
                                groupTotals[key] += d;
                        }
                    }
                }

                int progress = startPercent;
                if (totalRows > 0)
                    progress = startPercent + (recordCount * (endPercent - startPercent) / totalRows);

                progress = Math.Min(progress, endPercent);

                progressCallback?.Invoke(progress, $"Rendering PDF row {recordCount} of {totalRows}...");
            }
        }

        private float DrawGrandTotal(
            PdfGraphics graphics,
            ReportDefinition def,
            List<ReportColumn> logicalColumns,
            Dictionary<(int, int), decimal> grandTotals,
            float startY,
            float scaleFactor)
        {
            if (!def.PageSettings.ShowGrandTotal)
                return startY;

            PdfFont font =
                new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Bold);

            float y = startY;

            for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
            {
                float x = 0;

                foreach (var col in logicalColumns)
                {
                    float width = col.Width * scaleFactor;

                    string text = "";

                    if (x == 0 && lineNo == 1)
                        text = "GRAND TOTAL";

                    var key = (col.ColumnSerial, lineNo);

                    if (grandTotals.ContainsKey(key))
                        text = grandTotals[key].ToString(col.Format ?? "0.00");

                    graphics.DrawRectangle(PdfPens.Black, x, y, width, HeaderRowHeight);

                    graphics.DrawString(
                        text,
                        font,
                        PdfBrushes.Black,
                        new RectangleF(x, y, width, HeaderRowHeight),
                        new PdfStringFormat(
                            PdfTextAlignment.Right,
                            PdfVerticalAlignment.Middle));

                    x += width;
                }

                y += HeaderRowHeight;
            }

            return y;
        }

        private float DrawRecordCount(
            PdfGraphics graphics,
            ReportDefinition def,
            int recordCount,
            float startY,
            float pageWidth)
        {
            if (!def.PageSettings.ShowRecordCount)
                return startY;

            PdfFont font =
                new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Bold);

            graphics.DrawString(
                $"TOTAL RECORDS : {recordCount}",
                font,
                PdfBrushes.Black,
                new RectangleF(0, startY, pageWidth, 20),
                new PdfStringFormat(PdfTextAlignment.Right));

            return startY + 20;
        }

        private float CalculateScaleFactor(
            float pageWidth,
            List<ReportColumn> logicalColumns)
        {
            float totalDefinedWidth = logicalColumns.Sum(c => c.Width);

            if (totalDefinedWidth == 0)
                return 1;

            return pageWidth / totalDefinedWidth;
        }
    }
}
