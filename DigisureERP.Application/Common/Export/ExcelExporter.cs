using Syncfusion.XlsIO;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;

namespace DigisureERP.Application.Common.Excel;

public static class ExcelExporter
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public static byte[] Export<T>(IEnumerable<T> data, string sheetName = "Sheet1")
    {
        using ExcelEngine excelEngine = new();
        IApplication application = excelEngine.Excel;
        application.DefaultVersion = ExcelVersion.Xlsx;

        IWorkbook workbook = application.Workbooks.Create(1);
        IWorksheet sheet = workbook.Worksheets[0];
        sheet.Name = sheetName;

        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Header
        for (int c = 0; c < props.Length; c++)
        {
            var display = props[c].GetCustomAttribute<DisplayAttribute>();

            sheet.Range[1, c + 1].Text =
                display?.Name ?? props[c].Name;
        }

        // Data
        int row = 2;

        foreach (var item in data)
        {
            for (int c = 0; c < props.Length; c++)
            {
                var value = props[c].GetValue(item);

                sheet.Range[row, c + 1].Text =
                    value?.ToString() ?? "";
            }

            row++;
        }

        // Style
        IRange header = sheet.Range[1, 1, 1, props.Length];

        header.CellStyle.Font.Bold = true;
        header.CellStyle.Color = Syncfusion.Drawing.Color.SteelBlue;
        header.CellStyle.Font.Color = ExcelKnownColors.White;
        header.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

        sheet.Range["A2"].FreezePanes();

        sheet.UsedRange.AutofitColumns();

        using MemoryStream stream = new();

        workbook.SaveAs(stream);

        return stream.ToArray();
    }
}