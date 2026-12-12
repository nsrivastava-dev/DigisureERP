namespace DigisureERP.ReportRenderer;

public class ReportColumn
{
    public string    Header           { get; set; } = "";
    public int       Width            { get; set; }
    public TextAlign Align            { get; set; }
    public bool      IsTotalColumn    { get; set; }
    public string    Format           { get; set; } = "";
    public bool      IsMultiLineHeader { get; set; } = false;
    public MultiLineHeader? MultiLineHeader { get; set; }

    public required Func<object, object?> ValueSelector { get; set; }

    public int DetailLineNumber { get; set; } = 1;
    public int ColumnSerial     { get; set; } = 1;
}

public class MultiLineHeader
{
    public int HeaderLines { get; set; }
    public List<MultiLineHeaderText> HeaderTexts { get; set; } = [];
}

public class MultiLineHeaderText
{
    public int       LineNumber       { get; set; }
    public TextAlign Align            { get; set; } = TextAlign.Center;
    public int       MergeColumnCount { get; set; }
    public string?   Text             { get; set; }
}
