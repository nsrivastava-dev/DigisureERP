namespace DigisureERP.ReportRenderer;

public class ReportTextLine
{
    public int?      SerialNo   { get; set; }
    public string    Text       { get; set; } = "";
    public TextAlign Align      { get; set; }
    public int?      LineNumber { get; set; }
}
