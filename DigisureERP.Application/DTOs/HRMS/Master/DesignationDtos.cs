//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 27 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_DesignationExportRow
public class HRMS_DesignationExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Designation Code")]
    [ExportColumn(1)]
    public string? DesignationCode { get; set; }

    //======= Row Number 2 ===========
    [Display(Name = "Designation Name")]
    [ExportColumn(2)]
    public string? DesignationName { get; set; }

    //======= Row Number 3 ===========
    [Display(Name = "Class")]
    [ExportColumn(3)]
    public byte? Class { get; set; }

    //======= Row Number 4 ===========
    [Display(Name = "Man Power")]
    [ExportColumn(4)]
    public short? ManPower { get; set; }

    //======= Row Number 5 ===========
    [Display(Name = "Minimum Experiance")]
    [ExportColumn(5)]
    public byte? MinimumExperiance { get; set; }

    //======= Row Number 6 ===========
    [Display(Name = "Ideal Experiance")]
    [ExportColumn(6)]
    public byte? IdealExperiance { get; set; }

    //======= Row Number 7 ===========
    [Display(Name = "Professional Experiance")]
    [ExportColumn(7)]
    public byte? ProfessionalExperiance { get; set; }
}
#endregion

#region HRMS_DesignationLookupDto
public class HRMS_DesignationLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_DesignationDto        
public class HRMS_DesignationDto
{
        public string DgCode { get; set; } = string.Empty;
        public string DgName { get; set; } = string.Empty;
        public byte? DgClass { get; set; }
        public short? DgManpower { get; set; }
        public byte? DgExpMin { get; set; }
        public byte? DgExpIdeal { get; set; }
        public byte? DgExpPref { get; set; }
}
#endregion

#region HRMS_CreateDesignationDto
public class HRMS_CreateDesignationDto
{
    public string DgCode { get; set; } = string.Empty;
    public string DgName { get; set; } = string.Empty;
    public byte? DgClass { get; set; }
    public short? DgManpower { get; set; }
    public byte? DgExpMin { get; set; }
    public byte? DgExpIdeal { get; set; }
    public byte? DgExpPref { get; set; }
}
#endregion

#region HRMS_UpdateDesignationDto
public class HRMS_UpdateDesignationDto
{
    public string DgCode { get; set; } = string.Empty;
    public string DgName { get; set; } = string.Empty;
    public byte? DgClass { get; set; }
    public short? DgManpower { get; set; }
    public byte? DgExpMin { get; set; }
    public byte? DgExpIdeal { get; set; }
    public byte? DgExpPref { get; set; }
}
#endregion        