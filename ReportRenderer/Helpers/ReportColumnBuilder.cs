namespace DigisureERP.ReportRenderer;

public static class ReportColumnBuilder
{
    /// <summary>
    /// Creates a ReportColumn with a strongly-typed value selector.
    /// Use this when building a ReportDefinition from a List&lt;T&gt; data source.
    /// </summary>
    public static ReportColumn For<T>(
        string         header,
        int            width,
        TextAlign      align,
        Func<T, object?> selector,
        string?        format   = null,
        bool           isTotal  = false,
        int            serial   = 1,
        int            detailLine = 1)
    {
        return new ReportColumn
        {
            Header           = header,
            Width            = width,
            Align            = align,
            Format           = format ?? "",
            IsTotalColumn    = isTotal,
            ColumnSerial     = serial,
            DetailLineNumber = detailLine,
            ValueSelector    = row => selector((T)row) ?? DBNull.Value
        };
    }
}
