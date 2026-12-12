using System.Data;

namespace DigisureERP.ReportRenderer;

public interface IExcelReportRenderer
{
    byte[] Generate(
        DataTable data,
        ReportDefinition def,
        string dateFromTill,
        Action<int, string>? progressCallback = null);
}
