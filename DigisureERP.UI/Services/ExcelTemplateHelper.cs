
using Syncfusion.Drawing;
using Syncfusion.XlsIO;
using System.IO;

namespace DigisureERP.UI.Services
{
    public static class ExcelTemplateHelper
    {
        #region Overtime Excel Format

        private const int DropdownRows = 10000;

        public static byte[] GenerateOverTimeTemplate()
        {
            using ExcelEngine excelEngine = new ExcelEngine();

            IApplication application = excelEngine.Excel;
            application.DefaultVersion = ExcelVersion.Xlsx;

            IWorkbook workbook = application.Workbooks.Create(1);
            IWorksheet worksheet = workbook.Worksheets[0];

            worksheet.Name = "Overtime Entry";

            // 1. Column Headers
            string[] headers =
            {
                "Employee Code",
                "StartDate",
                "StartTime",
                "EndDate",
                "EndTime",
                "Approver Code",
                "Overtime Type"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Range[1, i + 1].Text = headers[i];
            }

            // 2. Header Styling
            IRange headerRange = worksheet.Range["A1:G1"];

            headerRange.CellStyle.Color = Color.FromArgb(31, 78, 121);

            headerRange.CellStyle.Font.Color = ExcelKnownColors.White;

            headerRange.CellStyle.Font.Bold = true;

            headerRange.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;

            headerRange.CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;

            worksheet.SetRowHeight(1, 28);

            // 3. Column Widths
            worksheet.SetColumnWidth(1, 20);
            worksheet.SetColumnWidth(2, 18);
            worksheet.SetColumnWidth(3, 15);
            worksheet.SetColumnWidth(4, 18);
            worksheet.SetColumnWidth(5, 15);
            worksheet.SetColumnWidth(6, 20);
            worksheet.SetColumnWidth(7, 22);

            // 4. Create Excel Table
            IListObject table = worksheet.ListObjects.Create(
                "OvertimeTable",
                worksheet.Range["A1:G2"]
            );

            table.BuiltInTableStyle =
                TableBuiltInStyles.TableStyleMedium2;

            // 5. Overtime Type Dropdown
            IDataValidation overtimeValidation =
                worksheet.Range[$"G2:G{DropdownRows}"].DataValidation;

            overtimeValidation.AllowType = ExcelDataType.User;

            overtimeValidation.ListOfValues = new[]
            {
                "Extra",
                "Replacement",
                "Holiday"
            };

            overtimeValidation.ShowErrorBox = true;

            overtimeValidation.ErrorBoxTitle =
                "Invalid Overtime Type";

            overtimeValidation.ErrorBoxText =
                "Please select Extra, Replacement or Holiday.";

            overtimeValidation.IsEmptyCellAllowed = true;

            // 6. Freeze Header
            worksheet.Range["A2"].FreezePanes();

            // 7. Generate Excel
            using MemoryStream stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }

        #endregion
    }
}
