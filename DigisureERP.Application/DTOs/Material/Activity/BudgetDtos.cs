//==============================Application@DTOs==============================
//== AUTHOR NAME : Nitesh Srivastava
//== CREATE DATE : 27 Aug 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.MATERIAL.Activity;

#region Material_BudgetExportRow
public class Material_BudgetExportRow
{
        [Display(Name = "B Ccentre")]
        [ExportColumn(1)]
        public string BCcentre { get; set; } = string.Empty;
    
        [Display(Name = "B Head")]
        [ExportColumn(2)]
        public int BHead { get; set; }
    
        [Display(Name = "B Season")]
        [ExportColumn(3)]
        public byte BSeason { get; set; }
    
        [Display(Name = "B Grant")]
        [ExportColumn(4)]
        public decimal? BGrant { get; set; }
    
        [Display(Name = "B A Grant")]
        [ExportColumn(5)]
        public decimal? BAGrant { get; set; }
    
        [Display(Name = "B Op Exp Ind")]
        [ExportColumn(6)]
        public decimal? BOpExpInd { get; set; }
    
        [Display(Name = "B Op Exp Po")]
        [ExportColumn(7)]
        public decimal? BOpExpPo { get; set; }
    
        [Display(Name = "B Op Exp Gi")]
        [ExportColumn(8)]
        public decimal? BOpExpGi { get; set; }
    
        [Display(Name = "B Op Exp Iss")]
        [ExportColumn(9)]
        public decimal? BOpExpIss { get; set; }
    
        [Display(Name = "B Exp Ind")]
        [ExportColumn(10)]
        public decimal? BExpInd { get; set; }
    
        [Display(Name = "B Exp Po")]
        [ExportColumn(11)]
        public decimal? BExpPo { get; set; }
    
        [Display(Name = "B Exp Gi")]
        [ExportColumn(12)]
        public decimal? BExpGi { get; set; }
    
        [Display(Name = "B Exp Iss")]
        [ExportColumn(13)]
        public decimal? BExpIss { get; set; }
    
        [Display(Name = "B Approver")]
        [ExportColumn(14)]
        public string? BApprover { get; set; }
    
        [Display(Name = "B Q Grant")]
        [ExportColumn(15)]
        public string? BQGrant { get; set; }
    
        [Display(Name = "B A Q Grant")]
        [ExportColumn(16)]
        public string? BAQGrant { get; set; }
    
        [Display(Name = "B Op Exp Q Ind")]
        [ExportColumn(17)]
        public string? BOpExpQInd { get; set; }
    
        [Display(Name = "B Op Exp Q Po")]
        [ExportColumn(18)]
        public string? BOpExpQPo { get; set; }
    
        [Display(Name = "B Op Exp Q Gi")]
        [ExportColumn(19)]
        public string? BOpExpQGi { get; set; }
    
        [Display(Name = "B Op Exp Q Iss")]
        [ExportColumn(20)]
        public string? BOpExpQIss { get; set; }
}
#endregion

#region Material_BudgetLookupDto
public class Material_BudgetLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Material_BudgetDto        
public class Material_BudgetDto
{
        public string BCcentre { get; set; } = string.Empty;
        public int BDataperiod { get; set; } 
        public int BHead { get; set; }
        public int BSeason { get; set; }
        public decimal? BGrant { get; set; }
        public decimal? BAGrant { get; set; }
        public decimal? BOpExpInd { get; set; }
        public decimal? BOpExpPo { get; set; }
        public decimal? BOpExpGi { get; set; }
        public decimal? BOpExpIss { get; set; }
        public decimal? BExpInd { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
        public string? BApprover { get; set; }
        public string? BQGrant { get; set; }
        public string? BAQGrant { get; set; }
        public string? BOpExpQInd { get; set; }
        public string? BOpExpQPo { get; set; }
        public string? BOpExpQGi { get; set; }
        public string? BOpExpQIss { get; set; }
}
#endregion

#region Material_CreateBudgetDto
public class Material_CreateBudgetDto
{
        public string BCcentre { get; set; } = string.Empty;
        public int BHead { get; set; }
        public int BSeason { get; set; }
        public decimal? BGrant { get; set; }
        public decimal? BAGrant { get; set; }
        public decimal? BOpExpInd { get; set; }
        public decimal? BOpExpPo { get; set; }
        public decimal? BOpExpGi { get; set; }
        public decimal? BOpExpIss { get; set; }
        public decimal? BExpInd { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
        public string? BApprover { get; set; }
        public string? BQGrant { get; set; }
        public string? BAQGrant { get; set; }
        public string? BOpExpQInd { get; set; }
        public string? BOpExpQPo { get; set; }
        public string? BOpExpQGi { get; set; }
        public string? BOpExpQIss { get; set; }
}
#endregion

#region Material_UpdateBudgetDto
public class Material_UpdateBudgetDto
{
        public decimal? BGrant { get; set; }
        public decimal? BAGrant { get; set; }
        public decimal? BOpExpInd { get; set; }
        public decimal? BOpExpPo { get; set; }
        public decimal? BOpExpGi { get; set; }
        public decimal? BOpExpIss { get; set; }
        public decimal? BExpInd { get; set; }
        public decimal? BExpPo { get; set; }
        public decimal? BExpGi { get; set; }
        public decimal? BExpIss { get; set; }
        public string? BApprover { get; set; }
        public string? BQGrant { get; set; }
        public string? BAQGrant { get; set; }
        public string? BOpExpQInd { get; set; }
        public string? BOpExpQPo { get; set; }
        public string? BOpExpQGi { get; set; }
        public string? BOpExpQIss { get; set; }
}
#endregion        