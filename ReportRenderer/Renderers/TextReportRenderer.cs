using System.Data;
using System.Text;

namespace DigisureERP.ReportRenderer
{
    public class TextReportRenderer
    {
        private int _currentLine;
        private int _pageNo;
        private StringBuilder _sb = new();

        private List<string?> _currentGroupKeys = [];
        private int _currentGroupLevel;

        private int _pageRecordCount;
        private int _groupRecordCount;
        private int _grandRecordCount;

        //private Dictionary<ReportColumn, decimal>? _pageTotals;
        //private Dictionary<ReportColumn, decimal>? _groupTotals;
        //private Dictionary<ReportColumn, decimal>? _grandTotals;

        private Dictionary<(int serial, int lineNo), decimal> _pageTotals  = new();
        private Dictionary<(int serial, int lineNo), decimal> _groupTotals = new();
        private Dictionary<(int serial, int lineNo), decimal> _grandTotals = new();

        // Pre-computed once per Render() call; shared by all helper methods.
        private List<ReportColumn> _masterColumns = [];
        private Dictionary<(int Serial, int Line), ReportColumn> _columnMap = new();

        private string _dateFromTillStr = string.Empty;


        private const string COLUMN_SEPARATOR = " | ";
        private const char ROW_SEPARATOR_CHAR = '-';
        private const char HEADER_SEPARATOR_CHAR = '=';


        #region Render
        public string Render(IEnumerable<DataRow> data, ReportDefinition def, Action<int, string>? progressCallback = null)
        {
            def.Validate();

            _masterColumns = def.GetLogicalColumns();
            _columnMap     = def.BuildColumnMap();

            _sb = new StringBuilder();
            _pageNo = 0;
            _currentLine = 0;
            _currentGroupKeys = [];

            _grandRecordCount = 0;

            _pageTotals = InitTotals(def);
            _groupTotals = InitTotals(def);
            _grandTotals = InitTotals(def);

            int actualWidth = GetTotalWidth(def);

            if (def.PageSettings.PageWidth < actualWidth)
            {
                def.PageSettings.PageWidth = actualWidth;
            }

            var rowList = data.ToList();
            int totalRows = rowList.Count;
            int processedRows = 0;

            progressCallback?.Invoke(5, "Initializing text report...");

            StartNewPage(def);

            bool columnHeaderPrintedForGroup = false;

            progressCallback?.Invoke(10, "Preparing report layout...");

            foreach (var row in rowList)
            {
                EnsurePageSpace(def, 1);

                if (def.GroupBy != null && def.GroupBy.Count > 0)
                {
                    for (int level = 0; level < def.GroupBy.Count; level++)
                    {
                        var grp = def.GroupBy[level];
                        string? key = grp.KeySelector(row)?.ToString();

                        if (_currentGroupKeys.Count <= level)
                        {
                            _currentGroupKeys.Add(key);
                            PrintGroupHeader(grp.GroupName, key);

                            _groupTotals = InitTotals(def);
                            _groupRecordCount = 0;
                            columnHeaderPrintedForGroup = false;
                        }
                        else if (_currentGroupKeys[level] != key)
                        {
                            _currentGroupLevel = level;

                            if (def.PageSettings.ShowGroupTotal)
                                PrintGroupTotal(def);

                            _currentGroupKeys[level] = key;
                            PrintGroupHeader(grp.GroupName, key);

                            _groupTotals = InitTotals(def);
                            _groupRecordCount = 0;
                            columnHeaderPrintedForGroup = false;
                        }
                    }
                }

                if (!columnHeaderPrintedForGroup)
                {
                    WriteColumnHeader(def);
                    columnHeaderPrintedForGroup = true;
                }

                PrintDetailLine(def, row);

                processedRows++;

                int progress = 10;
                if (totalRows > 0)
                {
                    progress = 10 + (processedRows * 75 / totalRows);
                }

                progress = Math.Min(progress, 85);

                progressCallback?.Invoke(progress, $"Rendering text row {processedRows} of {totalRows}...");
            }

            if (def.PageSettings.ShowGroupTotal && _currentGroupKeys.Any())
            {
                progressCallback?.Invoke(88, "Rendering group totals...");

                for (int i = _currentGroupKeys.Count - 1; i >= 0; i--)
                {
                    _currentGroupLevel = i;
                    PrintGroupTotal(def);
                }
            }

            if (def.PageSettings.ShowPageTotal)
            {
                progressCallback?.Invoke(92, "Rendering page totals...");
                PrintPageTotal(def);
            }

            if (def.PageSettings.ShowGrandTotal)
            {
                progressCallback?.Invoke(95, "Rendering grand total...");
                PrintGrandTotal(def);
            }

            progressCallback?.Invoke(98, "Rendering footer...");
            PrintFooter(def);

            progressCallback?.Invoke(100, "Text report ready");

            return _sb.ToString();
        }
        #endregion

        #region Page
        private void StartNewPage(ReportDefinition def)
        {
            if (_pageNo > 0) _sb.AppendLine("\f");

            _pageNo++;
            _currentLine = 0;
            _pageRecordCount = 0;
            _pageTotals = InitTotals(def);

            PrintHeader(def);
        }

        private void EnsurePageSpace(ReportDefinition def, int lines)
        {
            if (_currentLine + lines >= def.PageSettings.PageLength)
            {
                PrintPageTotal(def);
                PrintFooter(def);
                StartNewPage(def);
            }
        }
        #endregion

        #region Detail
        private void PrintDetailLine(ReportDefinition def, DataRow row)
        {
            for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
            {
                var line = new StringBuilder();

                foreach (var masterCol in _masterColumns)
                {
                    string text = "";

                    if (_columnMap.TryGetValue((masterCol.ColumnSerial, lineNo), out var currentCol))
                    {
                        object? raw = currentCol.ValueSelector(row);

                        if (raw != null && raw != DBNull.Value)
                        {
                            text = raw.ToString() ?? "";

                            if (currentCol.IsTotalColumn && decimal.TryParse(text, out decimal v))
                            {
                                var key = (currentCol.ColumnSerial, lineNo);
                                _pageTotals[key] += v;
                                _groupTotals[key] += v;
                                _grandTotals[key] += v;
                            }
                        }
                    }

                    line.Append(Align(text, masterCol.Width, masterCol.Align));

                    if (def.PageSettings.ShowColumnSeparator &&
                        masterCol != _masterColumns[^1])
                    {
                        line.Append(COLUMN_SEPARATOR);
                    }
                }

                WriteLine(line.ToString());
            }

            if (def.PageSettings.ShowRowSeparator)
                WriteLine(new string(ROW_SEPARATOR_CHAR, GetTotalWidth(def)));

            _pageRecordCount++;
            _groupRecordCount++;
            _grandRecordCount++;
        }
        #endregion

        #region Totals

        private void PrintGroupTotal(ReportDefinition def)
        {
            PrintMultiLineTotal(
                def,
                _groupTotals,
                $"{def.GroupBy[_currentGroupLevel].GroupName} TOTAL",
                '-',
                _groupRecordCount
            );
        }

        private void PrintPageTotal(ReportDefinition def)
        {
            PrintMultiLineTotal(
                def,
                _pageTotals,
                "PAGE TOTAL",
                '-',
                _pageRecordCount
            );
        }

        private void PrintGrandTotal(ReportDefinition def)
        {
            string caption = def.PageSettings.PageTotalCaption?.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(caption))
                caption = "GRAND TOTAL";

            PrintMultiLineTotal(
                def,
                _grandTotals,
                caption,
                '='
            );
        }
        #endregion

        #region Header / Footer

        private void PrintGroupHeader(string group, string? key)
        {
            WriteLine($"{group} : {key}");
        }

        private void WriteColumnHeader(ReportDefinition def)
        {
            int totalWidth = GetTotalWidth(def);

            // ================= MULTI HEADER DECORATION LINES =================
            bool hasMultiLine = _masterColumns.Any(c => c.IsMultiLineHeader && c.MultiLineHeader != null);

            int maxHeaderLines = hasMultiLine
                ? _masterColumns
                    .Where(c => c.IsMultiLineHeader && c.MultiLineHeader != null)
                    .Select(c => c.MultiLineHeader!.HeaderLines)
                    .DefaultIfEmpty(1)
                    .Max()
                : 1;

            for (int headerLine = 1; headerLine < maxHeaderLines; headerLine++)
            {
                var line = new StringBuilder();
                int index = 0;

                while (index < _masterColumns.Count)
                {
                    var col = _masterColumns[index];

                    if (col.IsMultiLineHeader && col.MultiLineHeader != null)
                    {
                        var headerText = col.MultiLineHeader.HeaderTexts
                            .FirstOrDefault(h => h.LineNumber == headerLine);

                        if (headerText != null)
                        {
                            int mergeCount = headerText.MergeColumnCount <= 0 ? 1 : headerText.MergeColumnCount;
                            int mergedWidth = 0;

                            for (int i = 0; i < mergeCount && index + i < _masterColumns.Count; i++)
                            {
                                mergedWidth += _masterColumns[index + i].Width;
                                if (def.PageSettings.ShowColumnSeparator && i < mergeCount - 1)
                                    mergedWidth += COLUMN_SEPARATOR.Length;
                            }

                            line.Append(Align(DecorateHeader(headerText.Text ?? "", mergedWidth), mergedWidth, headerText.Align));

                            if (def.PageSettings.ShowColumnSeparator && index + mergeCount < _masterColumns.Count)
                                line.Append(COLUMN_SEPARATOR);

                            index += mergeCount;
                            continue;
                        }
                    }

                    line.Append(new string(' ', col.Width));

                    if (def.PageSettings.ShowColumnSeparator && index < _masterColumns.Count - 1)
                        line.Append(COLUMN_SEPARATOR);

                    index++;
                }

                WriteLine(line.ToString());
            }

            // ================= ACTUAL COLUMN HEADER LINES =================

            for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
            {
                var headerLine = new StringBuilder();

                foreach (var masterCol in _masterColumns)
                {
                    _columnMap.TryGetValue((masterCol.ColumnSerial, lineNo), out var currentCol);
                    string headerText = currentCol?.Header ?? "";

                    headerLine.Append(Align(headerText, masterCol.Width, masterCol.Align));

                    if (def.PageSettings.ShowColumnSeparator && masterCol != _masterColumns[^1])
                        headerLine.Append(COLUMN_SEPARATOR);
                }

                WriteLine(headerLine.ToString());
            }

            // ================= HEADER SEPARATOR =================
            if (def.PageSettings.ShowColumnHeaderSeparator)
                WriteLine(new string(HEADER_SEPARATOR_CHAR, totalWidth));
            else
                WriteLine(new string('-', totalWidth));
        }
        private void PrintFooter(ReportDefinition def)
        {
            int width = GetTotalWidth(def);

            // ================= RECORD COUNT =================
            if (def.PageSettings.ShowRecordCount)
            {
                string recordCaption = def.PageSettings.RecordCaption.Text?.Trim() ?? "";

                // 🔥 Print only if caption is provided
                if (!string.IsNullOrWhiteSpace(recordCaption))
                {
                    WriteLine(Align($"{recordCaption} {_grandRecordCount}",
                        width,
                        def.PageSettings.RecordCaption.Align));
                }
            }

            // ================= CUSTOM FOOTERS =================
            foreach (var f in def.Footers)
            {
                WriteLine(Align(f.Text, width, f.Align));
            }
        }

        private void PrintHeader(ReportDefinition def)
        {
            int width = GetTotalWidth(def);

            foreach (var h in def.Headers)
                WriteLine(Align(h.Text, width, h.Align));

            if (!string.IsNullOrWhiteSpace(_dateFromTillStr))
                WriteLine(Align(_dateFromTillStr.Trim(), width, TextAlign.Center));

            string asOnCaption = def.PageSettings.AsOnCaption.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(asOnCaption))
                asOnCaption = "As On";

            string pageCaption = def.PageSettings.PageCaption.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(pageCaption))
                pageCaption = "Page";

            string asOnText = $"{asOnCaption} {DateTime.Now:dd/MM/yyyy HH:mm}";
            string pageText = $"{pageCaption} {_pageNo}";

            int spaces = width - asOnText.Length - pageText.Length;
            if (spaces < 1) spaces = 1;

            WriteLine(asOnText + new string(' ', spaces) + pageText);
            WriteLine(new string('-', width));
        }

        #endregion

        #region Helpers

        private Dictionary<(int, int), decimal> InitTotals(ReportDefinition def)
        {
            var d = new Dictionary<(int, int), decimal>();

            var totalColumns = def.Columns
                .Where(c => c.IsTotalColumn)
                .ToList();

            foreach (var c in totalColumns)
                d[(c.ColumnSerial, c.DetailLineNumber)] = 0m;

            return d;
        }

        private int GetTotalWidth(ReportDefinition def)
        {
            int baseWidth = _masterColumns.Sum(c => c.Width);

            if (def.PageSettings.ShowColumnSeparator)
            {
                int separatorWidth = (_masterColumns.Count - 1) * COLUMN_SEPARATOR.Length;
                baseWidth += separatorWidth;
            }

            return baseWidth;
        }

        private void WriteLine(string text)
        {
            _sb.AppendLine(text);
            _currentLine++;
        }

        private string Align(string text, int width, TextAlign align)
        {
            if (text == null)
                text = "";

            if (text.Length > width)
                text = text.Substring(0, width); // hard cut if overflow

            return align switch
            {
                TextAlign.Left => text.PadRight(width),
                TextAlign.Right => text.PadLeft(width),
                TextAlign.Center => text.PadLeft((width + text.Length) / 2).PadRight(width),
                _ => text.PadRight(width)
            };
        }
        private string DecorateHeader(string text, int width)
        {
            text = text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(text))
                return new string(' ', width);

            if (text.Length + 4 >= width)  // 4 = < > + 2 spaces
                return Align(text, width, TextAlign.Center);

            int dashCount = width - text.Length - 4;

            int leftDash = dashCount / 2;
            int rightDash = dashCount - leftDash;

            return "<"
                   + new string('-', leftDash)
                   + " " + text + " "
                   + new string('-', rightDash)
                   + ">";
        }

        private void PrintMultiLineTotal(
            ReportDefinition def,
            Dictionary<(int serial, int lineNo), decimal> totals,
            string caption,
            char borderChar,
            int recordCount = 0)
        {
            int width = GetTotalWidth(def);

            WriteLine(new string(borderChar, width));

            for (int lineNo = 1; lineNo <= def.DetailLinesPerRecord; lineNo++)
            {
                var line = new StringBuilder();
                int colIndex = 0;

                if (lineNo == 1)
                {
                    string captionText = recordCount > 0 ? $"{caption} ({recordCount})" : caption;

                    int usedWidth = 0;
                    int spanColumns = 0;

                    while (spanColumns < _masterColumns.Count && usedWidth < captionText.Length)
                    {
                        usedWidth += _masterColumns[spanColumns].Width;
                        if (def.PageSettings.ShowColumnSeparator && spanColumns < _masterColumns.Count - 1)
                            usedWidth += COLUMN_SEPARATOR.Length;
                        spanColumns++;
                    }

                    line.Append(Align(captionText, usedWidth, TextAlign.Left));
                    colIndex = spanColumns;
                }
                else
                {
                    line.Append(Align("", _masterColumns[0].Width, TextAlign.Left));
                    if (def.PageSettings.ShowColumnSeparator && _masterColumns.Count > 1)
                        line.Append(COLUMN_SEPARATOR);
                    colIndex = 1;
                }

                for (int i = colIndex; i < _masterColumns.Count; i++)
                {
                    var masterCol = _masterColumns[i];
                    string text = "";

                    if (_columnMap.TryGetValue((masterCol.ColumnSerial, lineNo), out var currentCol)
                        && currentCol.IsTotalColumn
                        && totals.TryGetValue((currentCol.ColumnSerial, lineNo), out decimal total))
                    {
                        text = total.ToString(currentCol.Format);
                    }

                    line.Append(Align(text, masterCol.Width, masterCol.Align));

                    if (def.PageSettings.ShowColumnSeparator && i < _masterColumns.Count - 1)
                        line.Append(COLUMN_SEPARATOR);
                }

                WriteLine(line.ToString());
            }

            WriteLine(new string(borderChar, width));
        }

        #endregion
    }
}
