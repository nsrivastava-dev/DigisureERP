//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 26 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_GradeExportRow
public class HRMS_GradeExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Grade Code")]
    [ExportColumn(1)]
    public string? GradeCode { get; set; }

    //======= Row Number 2 ===========
    [Display(Name = "Grade Name")]
    [ExportColumn(2)]
    public string? GradeName { get; set; }

    //======= Row Number 3 ===========
    [Display(Name = "Initial")]
    [ExportColumn(3)]
    public decimal Initial { get; set; }

    //======= Row Number 4 ===========
    [Display(Name = "Increment")]
    [ExportColumn(4)]
    public decimal? Increment { get; set; }

    //======= Row Number 5 ===========
    [Display(Name = "Salary")]
    [ExportColumn(5)]
    public decimal? Salary { get; set; }

    //======= Row Number 6 ===========
    [Display(Name = "Increment 2")]
    [ExportColumn(6)]
    public decimal? Increment2 { get; set; }

    //======= Row Number 7 ===========
    [Display(Name = "Salary 2")]
    [ExportColumn(7)]
    public decimal? Salary2 { get; set; }

    //======= Row Number 8 ===========
    [Display(Name = "Increment 3")]
    [ExportColumn(8)]
    public decimal? Increment3 { get; set; }

    //======= Row Number 9 ===========
    [Display(Name = "Salary 3")]
    [ExportColumn(9)]
    public decimal? Salary3 { get; set; }
}
#endregion

#region HRMS_GradeLookupDto
public class HRMS_GradeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion


#region HRMS_GradeDto        
public class HRMS_GradeDto
{
    public string GCode { get; set; } = string.Empty;
    public decimal GInitial { get; set; }
    public decimal? G1incr { get; set; }
    public decimal? G1sal { get; set; }
    public decimal? G2incr { get; set; }
    public decimal? G2sal { get; set; }
    public decimal? G3incr { get; set; }
    public decimal? G3sal { get; set; }
    public string GName { get; set; } = string.Empty;
}
#endregion

#region HRMS_CreateGradeDto
public class HRMS_CreateGradeDto
{
    public string GCode { get; set; } = string.Empty;
    public string GName { get; set; } = string.Empty;
    public decimal GInitial { get; set; }
    public decimal? G1incr { get; set; }
    public decimal? G1sal { get; set; }
    public decimal? G2incr { get; set; }
    public decimal? G2sal { get; set; }
    public decimal? G3incr { get; set; }
    public decimal? G3sal { get; set; }
}
#endregion

#region HRMS_UpdateGradeDto
public class HRMS_UpdateGradeDto
{
    public string GCode { get; set; } = string.Empty;
    public string GName { get; set; } = string.Empty;
    public decimal GInitial { get; set; }
    public decimal? G1incr { get; set; }
    public decimal? G1sal { get; set; }
    public decimal? G2incr { get; set; }
    public decimal? G2sal { get; set; }
    public decimal? G3incr { get; set; }
    public decimal? G3sal { get; set; }
}
#endregion