using System.Data;

namespace DigisureERP.ReportRenderer;

public interface ITextReportRenderer
{
    string Generate(
        DataTable data,
        ReportDefinition definition,
        Action<int, string>? progressCallback = null);
}
