using System.Data;

namespace DigisureERP.ReportRenderer;

public class TextReportRendererHelper : ITextReportRenderer
{
    public string Generate(
        DataTable data,
        ReportDefinition definition,
        Action<int, string>? progressCallback = null)
    {
        var renderer = new TextReportRenderer();
        return renderer.Render(data.AsEnumerable(), definition, progressCallback);
    }
}
