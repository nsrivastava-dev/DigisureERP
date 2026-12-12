using System.Data;
using System.Text;

namespace DigisureERP.ReportRenderer;

public class ReportHelper : IReportRenderer
{
    private readonly IExcelReportRenderer _excelHelper;
    private readonly IPdfReportRenderer   _pdfHelper;
    private readonly IHtmlReportRenderer  _htmlHelper;
    private readonly ITextReportRenderer  _textHelper;

    public ReportHelper(
        IExcelReportRenderer excelHelper,
        IPdfReportRenderer   pdfHelper,
        ITextReportRenderer  textHelper,
        IHtmlReportRenderer  htmlHelper)
    {
        _excelHelper = excelHelper;
        _pdfHelper   = pdfHelper;
        _htmlHelper  = htmlHelper;
        _textHelper  = textHelper;
    }

    public ReportResult Render<T>(
        ReportFormat     format,
        IEnumerable<T>   data,
        ReportDefinition def,
        string           dateRange,
        string           fileName,
        string           jobId)
    {
        var dt = DataTableConverter.ToDataTable(data);
        return Render(format, dt, def, dateRange, fileName, jobId);
    }

    public ReportResult Render(
        ReportFormat     format,
        DataTable        dt,
        ReportDefinition def,
        string           dateRange,
        string           fileName,
        string           jobId)
    {
        switch (format)
        {
            case ReportFormat.Excel:
            {
                var helper = new ExcelReportRendererHelper(_excelHelper);
                var bytes  = helper.GenerateToBytesSync(dt, def, dateRange,
                    (p, m) => ReportProgressStore.Update(jobId, p, m));

                return new ReportResult
                {
                    Bytes       = bytes,
                    ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    FileName    = $"{fileName}.xlsx"
                };
            }

            case ReportFormat.Pdf:
            {
                var helper = new PdfReportRendererHelper(_pdfHelper);
                var bytes  = helper.GenerateToBytesSync(dt, def, dateRange,
                    (p, m) => ReportProgressStore.Update(jobId, p, m));

                return new ReportResult
                {
                    Bytes       = bytes,
                    ContentType = "application/pdf",
                    FileName    = $"{fileName}.pdf"
                };
            }

            case ReportFormat.Text:
            {
                var bytes = Encoding.UTF8.GetBytes(
                    _textHelper.Generate(dt, def,
                        (p, m) => ReportProgressStore.Update(jobId, p, m)));

                return new ReportResult
                {
                    Bytes       = bytes,
                    ContentType = "text/plain",
                    FileName    = $"{fileName}.txt"
                };
            }

            case ReportFormat.Html:
            {
                var bytes = Encoding.UTF8.GetBytes(_htmlHelper.Generate(dt, def, dateRange));

                ReportProgressStore.Update(jobId, 100, "HTML Generated");

                return new ReportResult
                {
                    Bytes       = bytes,
                    ContentType = "text/html",
                    FileName    = $"{fileName}.html"
                };
            }

            default:
                throw new NotSupportedException($"ReportFormat '{format}' is not supported.");
        }
    }
}
