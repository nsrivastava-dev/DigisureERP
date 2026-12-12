namespace DigisureERP.ReportRenderer;

public sealed class ReportResult
{
    public required byte[] Bytes       { get; init; }
    public required string ContentType { get; init; }
    public required string FileName    { get; init; }
}
