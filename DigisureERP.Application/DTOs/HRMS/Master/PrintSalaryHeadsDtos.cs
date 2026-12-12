//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_PrintSalaryHeadsExportRow
public class HRMS_PrintSalaryHeadsExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Salary Head Code")]
    [ExportColumn(1)]
    public byte? SalaryHeadCode { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Salary Head Name")]
    [ExportColumn(2)]
    public string? SalaryHeadName { get; set; }


    //======= Row Number 3 ===========
    [Display(Name = "Short Name")]
    [ExportColumn(3)]
    public string? ShortName { get; set; }


    //======= Row Number 4 ===========
    [Display(Name = "Add Heads")]
    [ExportColumn(4)]
    public string? AddHeads { get; set; }


    //======= Row Number 5 ===========
    [Display(Name = "Subtract Heads")]
    [ExportColumn(5)]
    public string? SubtractHeads { get; set; }


    //======= Row Number 6 ===========
    [Display(Name = "Print Order")]
    [ExportColumn(6)]
    public byte? PrintOrder { get; set; }


    //======= Row Number 7 ===========
    [Display(Name = "Print Standard Value")]
    [ExportColumn(7)]
    public bool? PrintStandardValue { get; set; }


    //======= Row Number 8 ===========
    [Display(Name = "Print Days Value")]
    [ExportColumn(8)]
    public bool? PrintDaysValue { get; set; }


    //======= Row Number 9 ===========
    [Display(Name = "Line Number")]
    [ExportColumn(9)]
    public byte? LineNumber { get; set; }


    //======= Row Number 10 ===========
    [Display(Name = "Print Blank")]
    [ExportColumn(10)]
    public bool? PrintBlank { get; set; }
}
#endregion

#region HRMS_PrintSalaryHeadsLookupDto
public class HRMS_PrintSalaryHeadsLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_PrintSalaryHeadsDto        
public class HRMS_PrintSalaryHeadsDto
{
    public byte PsCode { get; set; }
    public string PsName { get; set; } = string.Empty;
    public string? PsShortName { get; set; }
    public string? PsAddHeads { get; set; }
    public string? PsSubtractHeads { get; set; }
    public byte? PsPrintOrder { get; set; }
    public bool? PsPrintStdValue { get; set; }
    public bool? PsPrintDaysValue { get; set; }
    public byte? PsLineNumber { get; set; }
    public bool? PsPrintBlank { get; set; }
}
#endregion

#region HRMS_CreatePrintSalaryHeadsDto
public class HRMS_CreatePrintSalaryHeadsDto
{
    public byte PsCode { get; set; }
    public string PsName { get; set; } = string.Empty;
    public string? PsShortName { get; set; }
    public string? PsAddHeads { get; set; }
    public string? PsSubtractHeads { get; set; }
    public byte? PsPrintOrder { get; set; }
    public bool? PsPrintStdValue { get; set; }
    public bool? PsPrintDaysValue { get; set; }
    public byte? PsLineNumber { get; set; }
    public bool? PsPrintBlank { get; set; }
}
#endregion

#region HRMS_UpdatePrintSalaryHeadsDto
public class HRMS_UpdatePrintSalaryHeadsDto
{
    public byte PsCode { get; set; }
    public string PsName { get; set; } = string.Empty;
    public string? PsShortName { get; set; }
    public string? PsAddHeads { get; set; }
    public string? PsSubtractHeads { get; set; }
    public byte? PsPrintOrder { get; set; }
    public bool? PsPrintStdValue { get; set; }
    public bool? PsPrintDaysValue { get; set; }
    public byte? PsLineNumber { get; set; }
    public bool? PsPrintBlank { get; set; }
}
#endregion