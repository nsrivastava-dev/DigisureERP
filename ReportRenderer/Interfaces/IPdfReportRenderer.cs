using System.Data;

namespace DigisureERP.ReportRenderer;

public interface IPdfReportRenderer
{
    byte[] Generate(
        DataTable data,
        ReportDefinition definition,
        string dateFromTill,
        Action<int, string>? progressCallback = null);
}
