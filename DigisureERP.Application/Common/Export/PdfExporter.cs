using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Grid;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Reflection;

namespace DigisureERP.Application.Common.Export;

public static class PdfExporter
{
    public const string ContentType = "application/pdf";

    public static byte[] Export<T>(IEnumerable<T> data, string title)
    {
        using PdfDocument document = new PdfDocument();

        document.PageSettings.Orientation = PdfPageOrientation.Landscape;
        document.PageSettings.Margins.All = 20;

        PdfPage page = document.Pages.Add();

        PdfGraphics graphics = page.Graphics;

        //==================== Title ====================
        PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 16, PdfFontStyle.Bold);

        graphics.DrawString(
            title,
            titleFont,
            PdfBrushes.DarkBlue,
            new PointF(0, 0));

        //==================== DataTable ====================
        DataTable table = new DataTable();

        var props = typeof(T)
        .GetProperties()
        .Select(p => new
        {
            Property = p,
            Export = p.GetCustomAttribute<ExportColumnAttribute>(),
            Display = p.GetCustomAttribute<DisplayAttribute>()
        })
        .Where(x => x.Export != null)
        .OrderBy(x => x.Export!.Order)
        .ToList();

        foreach (var p in props)
        {
            table.Columns.Add(p.Display?.Name ?? p.Property.Name);
        }

        foreach (var item in data)
        {
            DataRow row = table.NewRow();

            for (int i = 0; i < props.Count; i++)
            {
                object? value = props[i].Property.GetValue(item);

                row[i] = value ?? "";
            }

            table.Rows.Add(row);
        }

        //==================== PDF Grid ====================
        PdfGrid pdfGrid = new PdfGrid();

        pdfGrid.DataSource = table;

        pdfGrid.Style.CellPadding.All = 5;

        // Header Style
        pdfGrid.Headers[0].Style.BackgroundBrush = PdfBrushes.SteelBlue;
        pdfGrid.Headers[0].Style.TextBrush = PdfBrushes.White;
        pdfGrid.Headers[0].Style.Font =
            new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold);

        // Body Style
        pdfGrid.Style.Font =
            new PdfStandardFont(PdfFontFamily.Helvetica, 9);

        // Draw
        pdfGrid.Draw(page, new PointF(0, 35));

        //==================== Save ====================
        using MemoryStream stream = new MemoryStream();

        document.Save(stream);

        return stream.ToArray();
    }
}