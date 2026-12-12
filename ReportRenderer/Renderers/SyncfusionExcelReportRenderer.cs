using DigisureERP.ReportRenderer;
using Syncfusion.XlsIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigisureERP.ReportRenderer
{
    public class SyncfusionExcelReportRenderer : IExcelReportRenderer
    {
        public byte[] Generate(
            DataTable data,
            ReportDefinition def,
            string dateFromTill,
            Action<int, string>? progressCallback = null)
        {
            def.Validate();

            using (ExcelEngine engine = new ExcelEngine())
            {
                progressCallback?.Invoke(5, "Initializing Excel engine...");

                IApplication app = engine.Excel;
                app.DefaultVersion = ExcelVersion.Xlsx;

                IWorkbook workbook = app.Workbooks.Create(1);
                IWorksheet sheet = workbook.Worksheets[0];

                int row = 1;

                var logicalColumns = def.GetLogicalColumns();
                var columnMap      = def.BuildColumnMap();

                progressCallback?.Invoke(10, "Rendering report header...");
                row = DrawTopHeader(sheet, logicalColumns, dateFromTill, row, def);

                progressCallback?.Invoke(15, "Rendering column headers...");
                row = DrawMultiLineHeader(sheet, def, logicalColumns, columnMap, row);

                progressCallback?.Invoke(20, "Rendering report data...");
                row = DrawData(sheet, data, def, logicalColumns, columnMap, row, progressCallback);

                progressCallback?.Invoke(98, "Saving workbook...");
                using (MemoryStream ms = new MemoryStream())
                {
                    workbook.SaveAs(ms);
                    progressCallback?.Invoke(100, "Excel report ready");
                    return ms.ToArray();
                }
            }
        }

        #region HEADER

        private int DrawTopHeader(IWorksheet sheet, List<ReportColumn> logicalColumns, string dateFromTill, int row, ReportDefinition def)
        {
            int totalCols = logicalColumns.Count;

            foreach (var h in def.Headers)
            {
                var range = sheet.Range[row, 1, row, totalCols];
                range.Merge();
                range.Text = h.Text;

                range.CellStyle.Font.Bold = true;
                range.CellStyle.Font.Size = 14;
                range.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

                row++;
            }

            if (!string.IsNullOrEmpty(dateFromTill))
            {
                var range = sheet.Range[row, 1, row, totalCols];
                range.Merge();
                range.Text = dateFromTill;
                range.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                row++;
            }

            return row + 1;
        }

        #endregion

        #region MULTI HEADER

        private int DrawMultiLineHeader(IWorksheet sheet, ReportDefinition def, List<ReportColumn> logicalColumns, Dictionary<(int Serial, int Line), ReportColumn> columnMap, int startRow)
        {
            int row = startRow;
            int totalCols = logicalColumns.Count;

            int maxHeaderLines = logicalColumns
                .Where(c => c.MultiLineHeader != null)
                .SelectMany(c => c.MultiLineHeader!.HeaderTexts)
                .Select(h => h.LineNumber)
                .DefaultIfEmpty(0)
                .Max();

            for (int lineNo = 1; lineNo <= maxHeaderLines; lineNo++)
            {
                int col = 1;

                for (int i = 0; i < totalCols; i++)
                {
                    var column = logicalColumns[i];

                    string text = "";
                    int span = 1;

                    if (column.MultiLineHeader != null)
                    {
                        var header = column.MultiLineHeader!.HeaderTexts
                            .FirstOrDefault(x => x.LineNumber == lineNo);

                        if (header != null)
                        {
                            text = header.Text ?? "";
                            span = header.MergeColumnCount;
                        }
                    }

                    span = Math.Max(1, Math.Min(span, totalCols - i));

                    int startCol = col;
                    int endCol = col + span - 1;

                    var range = sheet.Range[row, startCol, row, endCol];
                    range.Merge();
                    range.Text = text;

                    range.CellStyle.Font.Bold = true;
                    range.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    range.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;

                    ApplyBorders(range);

                    col += span;
                    i += span - 1;
                }

                row++;
            }

            for (int detailLine = 1; detailLine <= def.DetailLinesPerRecord; detailLine++)
            {
                int col = 1;

                foreach (var logicalCol in logicalColumns)
                {
                    columnMap.TryGetValue((logicalCol.ColumnSerial, detailLine), out var colDef);
                    var cell = sheet.Range[row, col];
                    cell.Text = colDef?.Header ?? "";
                    cell.CellStyle.Font.Bold = true;
                    cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

                    ApplyBorders(cell);
                    col++;
                }

                row++;
            }

            return row;
        }

        #endregion

        #region DATA

        private int DrawData(
            IWorksheet sheet,
            DataTable data,
            ReportDefinition def,
            List<ReportColumn> logicalColumns,
            Dictionary<(int Serial, int Line), ReportColumn> columnMap,
            int startRow,
            Action<int, string>? progressCallback)
        {
            int row = startRow;
            int startDataRow = row;

            var groupStates = new Dictionary<GroupDefinition, string?>();
            var groupStartRows = new Dictionary<GroupDefinition, int>();
            var groups = def.GroupBy?.ToList() ?? new List<GroupDefinition>();

            foreach (var g in groups)
            {
                groupStates[g] = null;
                groupStartRows[g] = row;
            }

            int totalRows = data.Rows.Count;
            int processedRows = 0;

            foreach (DataRow dr in data.Rows)
            {
                for (int g = 0; g < groups.Count; g++)
                {
                    var group = groups[g];

                    string? newKey = group.KeySelector(dr);
                    string? oldKey = groupStates[group];

                    if (oldKey != null && oldKey != newKey)
                    {
                        for (int i = groups.Count - 1; i >= g; i--)
                        {
                            var closingGroup = groups[i];

                            row = DrawGroupTotal(
                                sheet,
                                logicalColumns,
                                columnMap,
                                groupStartRows[closingGroup],
                                row - 1,
                                row,
                                closingGroup.GroupName
                            );
                        }

                        for (int i = g; i < groups.Count; i++)
                            groupStartRows[groups[i]] = row;
                    }

                    if (oldKey != newKey)
                    {
                        row = DrawGroupHeader(sheet, logicalColumns, row, group.GroupName, newKey);
                        groupStartRows[group] = row;
                    }

                    groupStates[group] = newKey;
                }

                for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
                {
                    int col = 1;

                    foreach (var logicalCol in logicalColumns)
                    {
                        columnMap.TryGetValue((logicalCol.ColumnSerial, lineNo), out var colDef);
                        object? value = colDef?.ValueSelector(dr);

                        var cell = sheet.Range[row, col];

                        SetCellValue(cell, value, colDef?.Format);
                        ApplyAlignment(cell, logicalCol.Align);
                        ApplyBorders(cell);

                        col++;
                    }

                    row++;
                }

                processedRows++;

                int progress = 20;
                if (totalRows > 0)
                {
                    progress = 20 + (processedRows * 70 / totalRows);
                }

                progress = Math.Min(progress, 90);

                progressCallback?.Invoke(progress, $"Rendering row {processedRows} of {totalRows}...");
            }

            for (int i = groups.Count - 1; i >= 0; i--)
            {
                var group = groups[i];

                row = DrawGroupTotal(
                    sheet,
                    logicalColumns,
                    columnMap,
                    groupStartRows[group],
                    row - 1,
                    row,
                    group.GroupName
                );
            }

            int endDataRow = row - 1;

            if (def.PageSettings.ShowGrandTotal)
                row = DrawGrandTotal(sheet, logicalColumns, columnMap, startDataRow, endDataRow, row);

            return row;
        }

        #endregion

        #region GROUP TOTAL

        private int DrawGroupTotal(
            IWorksheet sheet,
            List<ReportColumn> logicalColumns,
            Dictionary<(int Serial, int Line), ReportColumn> columnMap,
            int startRow,
            int endRow,
            int row,
            string groupName)
        {
            bool hasTotalColumn = logicalColumns.Any(col =>
                columnMap.TryGetValue((col.ColumnSerial, 1), out var c) && c.IsTotalColumn);

            if (!hasTotalColumn)
                return row;

            int col = 1;
            string firstColumnLetter = GetExcelColumnName(1);

            foreach (var column in logicalColumns)
            {
                var cell = sheet.Range[row, col];

                if (col == 1)
                {
                    cell.Text = $"{groupName} TOTAL";
                    cell.CellStyle.Font.Bold = true;
                }
                else
                {
                    if (columnMap.TryGetValue((column.ColumnSerial, 1), out var colDef)
                        && colDef.IsTotalColumn)
                    {
                        string valueColumn = GetExcelColumnName(col);

                        cell.Formula =
                            $"SUMIF({firstColumnLetter}{startRow}:{firstColumnLetter}{endRow},\"<>*TOTAL*\",{valueColumn}{startRow}:{valueColumn}{endRow})";

                        cell.CellStyle.Font.Bold = true;
                    }
                }

                ApplyBorders(cell);
                col++;
            }

            return row + 1;
        }

        #endregion

        #region GRAND TOTAL

        private int DrawGrandTotal(
            IWorksheet sheet,
            List<ReportColumn> logicalColumns,
            Dictionary<(int Serial, int Line), ReportColumn> columnMap,
            int startRow,
            int endRow,
            int row)
        {
            int col = 1;
            string firstColumnLetter = GetExcelColumnName(1);

            foreach (var column in logicalColumns)
            {
                var cell = sheet.Range[row, col];

                if (col == 1)
                {
                    cell.Text = "GRAND TOTAL";
                    cell.CellStyle.Font.Bold = true;
                }
                else
                {
                    if (columnMap.TryGetValue((column.ColumnSerial, 1), out var colDef)
                        && colDef.IsTotalColumn)
                    {
                        string valueColumn = GetExcelColumnName(col);

                        cell.Formula =
                            $"SUMIF({firstColumnLetter}{startRow}:{firstColumnLetter}{endRow},\"<>*TOTAL*\",{valueColumn}{startRow}:{valueColumn}{endRow})";

                        cell.CellStyle.Font.Bold = true;
                    }
                }

                ApplyBorders(cell);
                col++;
            }

            return row + 1;
        }

        #endregion

        #region CELL VALUE HANDLER

        private void SetCellValue(IRange cell, object? value, string? format)
        {
            if (value == null || value == DBNull.Value)
            {
                cell.Text = "";
                return;
            }

            if (value is int i)
                cell.Number = i;
            else if (value is long l)
                cell.Number = l;
            else if (value is decimal d)
                cell.Number = (double)d;
            else if (value is double db)
                cell.Number = db;
            else if (value is float f)
                cell.Number = f;
            else if (value is DateTime dt)
                cell.DateTime = dt;
            else
                cell.Text = value.ToString();

            if (!string.IsNullOrEmpty(format))
                cell.NumberFormat = format;
        }

        #endregion

        #region ALIGNMENT

        private void ApplyAlignment(IRange cell, TextAlign align)
        {
            if (align == TextAlign.Right)
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignRight;
            else if (align == TextAlign.Center)
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
            else
                cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;
        }

        #endregion

        #region BORDERS

        private void ApplyBorders(IRange range)
        {
            range.CellStyle.Borders[ExcelBordersIndex.EdgeLeft].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeRight].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeTop].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Thin;
            range.CellStyle.Borders[ExcelBordersIndex.DiagonalUp].LineStyle = ExcelLineStyle.None;
            range.CellStyle.Borders[ExcelBordersIndex.DiagonalDown].LineStyle = ExcelLineStyle.None;
        }

        #endregion

        #region EXCEL COLUMN NAME

        private string GetExcelColumnName(int columnNumber)
        {
            string columnName = "";

            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                columnNumber = (columnNumber - modulo) / 26;
            }

            return columnName;
        }

        #endregion

        #region GROUP HEADER

        private int DrawGroupHeader(
            IWorksheet sheet,
            List<ReportColumn> logicalColumns,
            int row,
            string groupName,
            string? groupKey)
        {
            var cell = sheet.Range[row, 1];

            cell.Text = $"{groupName} : {groupKey}";
            cell.CellStyle.Font.Bold = true;
            cell.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignLeft;

            sheet.Range[row, 1, row, logicalColumns.Count].Merge();
            ApplyBorders(sheet.Range[row, 1, row, logicalColumns.Count]);

            return row + 1;
        }

        #endregion
    }
}
