//==============================Application@DTOs==============================
//== AUTHOR NAME : Jaya Srivastava
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_VoucherTypeExportRow
public class Finance_VoucherTypeExportRow
{
        [Display(Name = "Vt Code")]
        [ExportColumn(1)]
        public string VtCode { get; set; } = string.Empty;
    
        [Display(Name = "Vt Name")]
        [ExportColumn(2)]
        public string VtName { get; set; } = string.Empty;
    
        [Display(Name = "Vt L Number")]
        [ExportColumn(3)]
        public int? VtLNumber { get; set; }
    
        [Display(Name = "Vt Nature")]
        [ExportColumn(4)]
        public byte? VtNature { get; set; }
    
        [Display(Name = "Vt Monthly Number")]
        [ExportColumn(5)]
        public bool? VtMonthlyNumber { get; set; }
    
        [Display(Name = "Vt Datewise Number")]
        [ExportColumn(6)]
        public bool? VtDatewiseNumber { get; set; }
}
#endregion

#region Finance_VoucherTypeLookupDto
public class Finance_VoucherTypeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_VoucherTypeDto        
public class Finance_VoucherTypeDto
{
        public string VtCode { get; set; } = string.Empty;
        public string VtName { get; set; } = string.Empty;
        public int? VtLNumber { get; set; }
        public byte? VtNature { get; set; }
        public bool? VtMonthlyNumber { get; set; }
        public bool? VtDatewiseNumber { get; set; }
}
#endregion

#region Finance_CreateVoucherTypeDto
public class Finance_CreateVoucherTypeDto
{
        public string VtCode { get; set; } = string.Empty;
        public string VtName { get; set; } = string.Empty;
        public int? VtLNumber { get; set; }
        public byte? VtNature { get; set; }
        public bool? VtMonthlyNumber { get; set; }
        public bool? VtDatewiseNumber { get; set; }
}
#endregion

#region Finance_UpdateVoucherTypeDto
public class Finance_UpdateVoucherTypeDto
{
        public string VtName { get; set; } = string.Empty;
        public int? VtLNumber { get; set; }
        public byte? VtNature { get; set; }
        public bool? VtMonthlyNumber { get; set; }
        public bool? VtDatewiseNumber { get; set; }
}
#endregion        