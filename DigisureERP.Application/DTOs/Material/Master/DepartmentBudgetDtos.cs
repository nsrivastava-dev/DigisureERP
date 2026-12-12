//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 06 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Material.Master;

#region Material_DepartmentBudgetExportRow
public class DepartmentBudgetExportRow
{
    [Display(Name = "Data Period")]
    [ExportColumn(1)]
    public string? BDataperiod { get; set; }

    [Display(Name = "Department Name")]
    [ExportColumn(2)]
    public string? BDepartment { get; set; }

    [Display(Name = "Budget Code")]
    [ExportColumn(3)]
    public string? BBudgetCode { get; set; }
}
#endregion

#region Material_DepartmentBudgetLookupDto
public class DepartmentBudgetLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_DepartmentBudgetDto        
public class DepartmentBudgetDto
{
        public short? BDataperiod { get; set; }
        public string? BDepartment { get; set; } 
        public int? BBudgetCode { get; set; }
        public decimal? BAmount { get; set; }
        public decimal? BExpLpr { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
}
#endregion

#region Material_CreateDepartmentBudgetDto
public class CreateDepartmentBudgetDto
{
        public short? BDataperiod { get; set; }
        public string? BDepartment { get; set; }
        public int? BBudgetCode { get; set; }
        public decimal? BAmount { get; set; }
        public decimal? BExpLpr { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
}
#endregion

#region Material_UpdateDepartmentBudgetDto
public class UpdateDepartmentBudgetDto
{
        public decimal? BAmount { get; set; }
        public decimal? BExpLpr { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
}
#endregion        