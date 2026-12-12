//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_HolidayExportRow
public class HRMS_HolidayExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Date")]
    [ExportColumn(1)]
    public DateTime Date { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Reason")]
    [ExportColumn(2)]
    public string? Reason { get; set; }


    //======= Row Number 3 ===========
    [Display(Name = "Number Of Days")]
    [ExportColumn(3)]
    public string? NumberOfDays { get; set; }


    //======= Row Number 4 ===========
    [Display(Name = "Gudgeted Holiday")]
    [ExportColumn(4)]
    public string? GudgetedHoliday { get; set; }
}
#endregion

#region HRMS_HolidayLookupDto
public class HRMS_HolidayLookupDto
{
    public DateTime? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_HolidayDto        
public class HRMS_HolidayDto
{
        public DateTime HyDate { get; set; }
        public string HyReason { get; set; } = string.Empty;
        public string? HyNoofdays { get; set; }
        public string? HyGudgetedholiday { get; set; }
}
#endregion

#region HRMS_CreateHolidayDto
public class HRMS_CreateHolidayDto
{
        public DateTime HyDate { get; set; }
        public string HyReason { get; set; } = string.Empty;
        public string? HyNoofdays { get; set; }
        public string? HyGudgetedholiday { get; set; }
}
#endregion

#region HRMS_UpdateHolidayDto
public class HRMS_UpdateHolidayDto
{
    public DateTime HyDate { get; set; }
    public string HyReason { get; set; } = string.Empty;
    public string? HyNoofdays { get; set; }
    public string? HyGudgetedholiday { get; set; }
}
#endregion        