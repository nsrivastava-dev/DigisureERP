using System.Data;

namespace DigisureERP.ReportRenderer;

public interface IReportRenderer
{
    ReportResult Render(
        ReportFormat     format,
        DataTable        dt,
        ReportDefinition def,
        string           dateRange,
        string           fileName,
        string           jobId);

    ReportResult Render<T>(
        ReportFormat     format,
        IEnumerable<T>   data,
        ReportDefinition def,
        string           dateRange,
        string           fileName,
        string           jobId);
}
