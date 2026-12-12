using System.Data;
using System.Text;

namespace DigisureERP.ReportRenderer;

public class HtmlReportRenderer : IHtmlReportRenderer
{
    public string Generate(DataTable data, ReportDefinition def, string dateFromTill)
    {
        def.Validate();

        var logicalColumns = def.GetLogicalColumns();
        var columnMap      = def.BuildColumnMap();

        StringBuilder html = new StringBuilder();

        html.Append("<html><head>");
        html.Append(GetCss());
        html.Append("</head><body>");

        html.Append("<table class='report-table'>");

        html.Append(DrawTopHeader(def, dateFromTill, logicalColumns.Count));
        html.Append(DrawMultiLineHeader(def, logicalColumns, columnMap));
        html.Append(DrawData(data, def, logicalColumns, columnMap));

        html.Append("</table>");

        html.Append("</body></html>");

        return html.ToString();
    }

    #region CSS

    private string GetCss()
    {
        return @"
            <style>
            body{
                font-family: Arial;
                font-size:12px;
            }

            table.report-table{
                border-collapse: collapse;
                width:100%;
            }

            table.report-table th,
            table.report-table td{
                border:1px solid black;
                padding:4px;
            }

            table.report-table th{
                font-weight:bold;
                background:#f5f5f5;
                text-align:center;
            }

            .text-right{ text-align:right; }
            .text-center{ text-align:center; }
            .text-left{ text-align:left; }

            .group-header{
                font-weight:bold;
                background:#eaeaea;
            }

            .group-total{
                font-weight:bold;
                background:#f0f0f0;
            }

            .grand-total{
                font-weight:bold;
                background:#dcdcdc;
            }

            @media print{
                table{
                    page-break-inside:auto;
                }
                tr{
                    page-break-inside:avoid;
                }
            }
            </style>";
    }

    #endregion

    #region TOP HEADER

    private string DrawTopHeader(ReportDefinition def, string dateFromTill, int totalCols)
    {
        StringBuilder html = new StringBuilder();

        foreach (var h in def.Headers)
        {
            html.Append("<tr>");
            html.Append($"<th colspan='{totalCols}' style='font-size:18px;'>");
            html.Append(h.Text);
            html.Append("</th>");
            html.Append("</tr>");
        }

        if (!string.IsNullOrEmpty(dateFromTill))
        {
            html.Append("<tr>");
            html.Append($"<th colspan='{totalCols}'>");
            html.Append(dateFromTill);
            html.Append("</th>");
            html.Append("</tr>");
        }

        return html.ToString();
    }

    #endregion

    #region MULTI HEADER

    private string DrawMultiLineHeader(ReportDefinition def, List<ReportColumn> logicalColumns, Dictionary<(int Serial, int Line), ReportColumn> columnMap)
    {
        StringBuilder html = new StringBuilder();
        int totalCols = logicalColumns.Count;

        int maxHeaderLines = logicalColumns
            .Where(c => c.MultiLineHeader != null)
            .SelectMany(c => c.MultiLineHeader!.HeaderTexts)
            .Select(h => h.LineNumber)
            .DefaultIfEmpty(0)
            .Max();

        for (int lineNo = 1; lineNo <= maxHeaderLines; lineNo++)
        {
            html.Append("<tr>");

            int i = 0;

            while (i < totalCols)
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

                html.Append($"<th colspan='{span}'>{text}</th>");

                i += span;
            }

            html.Append("</tr>");
        }

        for (int detailLine = 1; detailLine <= def.DetailLinesPerRecord; detailLine++)
        {
            html.Append("<tr>");

            foreach (var logicalCol in logicalColumns)
            {
                columnMap.TryGetValue((logicalCol.ColumnSerial, detailLine), out var colDef);
                html.Append("<th>");
                html.Append(colDef?.Header ?? "");
                html.Append("</th>");
            }

            html.Append("</tr>");
        }

        return html.ToString();
    }

    #endregion

    #region DATA

    private string DrawData(DataTable data, ReportDefinition def, List<ReportColumn> logicalColumns, Dictionary<(int Serial, int Line), ReportColumn> columnMap)
    {
        StringBuilder html = new StringBuilder();

        var groupStates = new Dictionary<GroupDefinition, string?>();
        var groupTotals = new Dictionary<GroupDefinition, Dictionary<int, decimal>>();

        foreach (var g in def.GroupBy)
        {
            groupStates[g] = null;
            groupTotals[g] = new Dictionary<int, decimal>();
        }

        Dictionary<int, decimal> grandTotals = new Dictionary<int, decimal>();

        foreach (DataRow dr in data.Rows)
        {
            foreach (var group in def.GroupBy)
            {
                string newKey = group.KeySelector(dr);
                string? oldKey = groupStates[group];

                if (oldKey != null && oldKey != newKey)
                {
                    html.Append(DrawGroupTotal(logicalColumns, columnMap, groupTotals[group], group.GroupName));

                    groupTotals[group].Clear();
                }

                if (oldKey != newKey)
                {
                    html.Append(DrawGroupHeader(logicalColumns.Count, group.GroupName, newKey));
                }

                groupStates[group] = newKey;
            }

            for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
            {
                html.Append("<tr>");

                int colIndex = 1;

                foreach (var logicalCol in logicalColumns)
                {
                    columnMap.TryGetValue((logicalCol.ColumnSerial, lineNo), out var colDef);
                    object? value = colDef?.ValueSelector(dr);

                    string css = GetAlignmentClass(logicalCol.Align);

                    html.Append($"<td class='{css}'>");
                    html.Append(value);
                    html.Append("</td>");

                    if (colDef != null && colDef.IsTotalColumn && value != null)
                    {
                        decimal val = Convert.ToDecimal(value);

                        if (!grandTotals.ContainsKey(colIndex))
                            grandTotals[colIndex] = 0;

                        grandTotals[colIndex] += val;

                        foreach (var g in def.GroupBy)
                        {
                            if (!groupTotals[g].ContainsKey(colIndex))
                                groupTotals[g][colIndex] = 0;

                            groupTotals[g][colIndex] += val;
                        }
                    }

                    colIndex++;
                }

                html.Append("</tr>");
            }
        }

        foreach (var g in def.GroupBy.ToList().AsEnumerable().Reverse())
        {
            html.Append(DrawGroupTotal(logicalColumns, columnMap, groupTotals[g], g.GroupName));
        }
        if (def.PageSettings.ShowGrandTotal)
            html.Append(DrawGrandTotal(logicalColumns, grandTotals));

        return html.ToString();
    }

    #endregion

    #region GROUP HEADER

    private string DrawGroupHeader(int colCount, string groupName, string? groupKey)
    {
        return $"<tr class='group-header'><td colspan='{colCount}'>{groupName} : {groupKey}</td></tr>";
    }

    #endregion

    #region GROUP TOTAL

    private string DrawGroupTotal(
        List<ReportColumn> columns,
        Dictionary<(int Serial, int Line), ReportColumn> columnMap,
        Dictionary<int, decimal> totals,
        string groupName)
    {
        bool hasTotalColumn = columns.Any(col =>
            columnMap.TryGetValue((col.ColumnSerial, 1), out var c) && c.IsTotalColumn);

        // IF NO TOTAL COLUMN → DO NOT PRINT GROUP TOTAL
        if (!hasTotalColumn)
            return "";

        StringBuilder html = new StringBuilder();

        html.Append("<tr class='group-total'>");

        for (int i = 1; i <= columns.Count; i++)
        {
            if (i == 1)
            {
                html.Append($"<td>{groupName} TOTAL</td>");
            }
            else
            {
                if (totals.ContainsKey(i))
                    html.Append($"<td class='text-right'>{totals[i]}</td>");
                else
                    html.Append("<td></td>");
            }
        }

        html.Append("</tr>");

        return html.ToString();
    }

    #endregion

    #region GRAND TOTAL

    private string DrawGrandTotal(List<ReportColumn> columns, Dictionary<int, decimal> totals)
    {
        StringBuilder html = new StringBuilder();

        html.Append("<tr class='grand-total'>");

        for (int i = 1; i <= columns.Count; i++)
        {
            if (i == 1)
                html.Append("<td>GRAND TOTAL</td>");
            else
            {
                if (totals.ContainsKey(i))
                    html.Append($"<td class='text-right'>{totals[i]}</td>");
                else
                    html.Append("<td></td>");
            }
        }

        html.Append("</tr>");

        return html.ToString();
    }

    #endregion

    #region ALIGNMENT

    private string GetAlignmentClass(TextAlign align)
    {
        if (align == TextAlign.Right)
            return "text-right";

        if (align == TextAlign.Center)
            return "text-center";

        return "text-left";
    }

    #endregion
}