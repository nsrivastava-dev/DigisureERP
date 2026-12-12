//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_ClassExportRow
public class HRMS_ClassExportRow
{
    [Display(Name = "Class Code")]
    [ExportColumn(1)]
    public string? ClassCode { get; set; }

    [Display(Name = "Class Name")]
    [ExportColumn(2)]
    public string? ClassName { get; set; }

    [Display(Name = "Salary Payable Account Code")]
    [ExportColumn(3)]
    public string? SalaryPayableAcCode { get; set; }

    [Display(Name = "Salary Rounding Account Code")]
    [ExportColumn(4)]
    public string? SalaryRoundingAcCode { get; set; }
}
#endregion

#region HRMS_ClassLookupDto
public class HRMS_ClassLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_ClassDto        
public class HRMS_ClassDto
{
        public string ClCode { get; set; } = string.Empty;
        public string ClName { get; set; } = string.Empty;
        public string? ClSalaryPayableAcCode { get; set; }
        public string? ClSalaryRoundingAcCode { get; set; }
}
#endregion

#region HRMS_CreateClassDto
public class HRMS_CreateClassDto
{
        public string ClCode { get; set; } = string.Empty;
        public string ClName { get; set; } = string.Empty;
        public string? ClSalaryPayableAcCode { get; set; }
        public string? ClSalaryRoundingAcCode { get; set; }
}
#endregion

#region HRMS_UpdateClassDto
public class HRMS_UpdateClassDto
{
        public string ClCode { get; set; } = string.Empty;
        public string ClName { get; set; } = string.Empty;
        public string? ClSalaryPayableAcCode { get; set; }
        public string? ClSalaryRoundingAcCode { get; set; }
}
#endregion        