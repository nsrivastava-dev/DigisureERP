namespace DigisureERP.ReportRenderer;

public class ReportDefinition
{
    public List<ReportTextLine>  Headers      { get; set; } = [];
    public List<ReportTextLine>  Footers      { get; set; } = [];
    public List<ReportColumn>    Columns      { get; set; } = [];
    public PageSettings          PageSettings { get; set; } = new();
    public List<GroupDefinition> GroupBy      { get; set; } = [];

    public bool IsMultiLineDetail    { get; set; } = false;
    public int  DetailLinesPerRecord { get; set; } = 1;

    /// <summary>
    /// Returns the logical (layout-master) columns: line-1 columns ordered by ColumnSerial.
    /// Pre-compute this once per render and reuse — never call inline per row.
    /// </summary>
    public List<ReportColumn> GetLogicalColumns()
        => Columns
            .Where(c => c.DetailLineNumber == 1)
            .OrderBy(c => c.ColumnSerial)
            .ToList();

    /// <summary>
    /// Builds an O(1) lookup from (ColumnSerial, DetailLineNumber) → ReportColumn.
    /// Pre-compute this once per render and replace all FirstOrDefault column searches.
    /// </summary>
    public Dictionary<(int Serial, int Line), ReportColumn> BuildColumnMap()
        => Columns.ToDictionary(c => (c.ColumnSerial, c.DetailLineNumber));

    /// <summary>
    /// Validates the definition before rendering. Throws <see cref="InvalidOperationException"/>
    /// if any column is missing a <see cref="ReportColumn.ValueSelector"/>.
    /// Call this at the top of each renderer's Generate() method.
    /// </summary>
    public void Validate()
    {
        if (Columns.Count == 0)
            throw new InvalidOperationException("ReportDefinition must have at least one column.");

        var missing = Columns
            .Where(c => c.ValueSelector is null)
            .Select(c => string.IsNullOrEmpty(c.Header) ? $"(serial {c.ColumnSerial})" : c.Header)
            .ToList();

        if (missing.Count > 0)
            throw new InvalidOperationException(
                $"ValueSelector is not set for column(s): {string.Join(", ", missing)}. " +
                "Use ReportColumnBuilder.For<T>() to build columns with typed selectors.");
    }
}
