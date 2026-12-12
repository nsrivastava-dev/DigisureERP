using DigisureERP.ReportRenderer;
using System;
using System.Data;
using System.IO;

namespace DigisureERP.ReportRenderer
{
    public class PdfReportRendererHelper
    {
        private readonly IPdfReportRenderer _renderer;
        public PdfReportRendererHelper(IPdfReportRenderer renderer)
        {
            _renderer = renderer;
        }

        public void GenerateToFile(
           DataTable data,
           ReportDefinition definition,
           string dateFromTill,
           string filePath)
        {
            var bytes = _renderer.Generate(data, definition, dateFromTill);
            File.WriteAllBytes(filePath, bytes);
        }
        public void GenerateToFileSync(
          DataTable data,
          ReportDefinition definition,
          string dateFromTill,
          string filePath)
        {
            var bytes = _renderer.Generate(data, definition, dateFromTill);
            File.WriteAllBytes(filePath, bytes);
        }

        public byte[] GenerateToBytesSync(
            DataTable data,
            ReportDefinition definition,
            string dateFromTill,
            Action<int, string>? progressCallback = null)
        {
            return _renderer.Generate(data, definition, dateFromTill, progressCallback);
        }
    }
}
