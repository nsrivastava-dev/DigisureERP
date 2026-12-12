using DigisureERP.ReportRenderer;
using System.Data;

namespace DigisureERP.UI.Services
{

    public static class ReportDefHelper
    {
        public static ReportColumn GetReportColumn(string Header, string columnName, int ColumnSerial, int Width = 10, TextAlign Align = TextAlign.Left,bool isTotal = false)

        {

            ReportColumn reportColumn = new ReportColumn

            {

                Header = Header,

                Width = Width,

                Align = Align,

                IsTotalColumn = isTotal,

                ColumnSerial = ColumnSerial,

                DetailLineNumber = 1,

                ValueSelector = r => ((DataRow)r)[columnName]

            };

            return reportColumn;

        }
    }

}
