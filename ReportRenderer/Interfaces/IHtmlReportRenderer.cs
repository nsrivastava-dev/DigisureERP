using DigisureERP.ReportRenderer;
using System.Data;

namespace DigisureERP.ReportRenderer;

public interface IHtmlReportRenderer
{
    string Generate(
        DataTable data,
        ReportDefinition def,
        string dateFromTill
    );
}