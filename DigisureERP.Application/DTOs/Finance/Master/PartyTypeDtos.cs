//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 10 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_PartyTypeExportRow
public class Finance_PartyTypeExportRow
{
        [Display(Name = "Pt Code")]
        [ExportColumn(1)]
        public string PtCode { get; set; } = string.Empty;
    
        [Display(Name = "Pt Name")]
        [ExportColumn(2)]
        public string PtName { get; set; } = string.Empty;
    
        [Display(Name = "Pt C Tds")]
        [ExportColumn(3)]
        public decimal? PtCTds { get; set; }
    
        [Display(Name = "Pt I Tds")]
        [ExportColumn(4)]
        public decimal? PtITds { get; set; }
    
        [Display(Name = "Pt C Sc")]
        [ExportColumn(5)]
        public decimal? PtCSc { get; set; }
    
        [Display(Name = "Pt I Sc")]
        [ExportColumn(6)]
        public decimal? PtISc { get; set; }
    
        [Display(Name = "Pt Tax Deduction Account")]
        [ExportColumn(7)]
        public string? PtTaxDeductionAccount { get; set; }
    
        [Display(Name = "Pt C Ec")]
        [ExportColumn(8)]
        public decimal? PtCEc { get; set; }
    
        [Display(Name = "Pt I Ec")]
        [ExportColumn(9)]
        public decimal? PtIEc { get; set; }
    
        [Display(Name = "Pt Section")]
        [ExportColumn(10)]
        public string? PtSection { get; set; }
    
        [Display(Name = "Pt C Sh Education Cess")]
        [ExportColumn(11)]
        public decimal? PtCShEducationCess { get; set; }
    
        [Display(Name = "Pt I Sh Education Cess")]
        [ExportColumn(12)]
        public decimal? PtIShEducationCess { get; set; }
}
#endregion

#region Finance_PartyTypeLookupDto
public class Finance_PartyTypeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_PartyTypeDto        
public class Finance_PartyTypeDto
{
        public string PtCode { get; set; } = string.Empty;
        public string PtName { get; set; } = string.Empty;
        public decimal? PtCTds { get; set; }
        public decimal? PtITds { get; set; }
        public decimal? PtCSc { get; set; }
        public decimal? PtISc { get; set; }
        public string? PtTaxDeductionAccount { get; set; }
        public decimal? PtCEc { get; set; }
        public decimal? PtIEc { get; set; }
        public string? PtSection { get; set; }
        public decimal? PtCShEducationCess { get; set; }
        public decimal? PtIShEducationCess { get; set; }
}
#endregion

#region Finance_CreatePartyTypeDto
public class Finance_CreatePartyTypeDto
{
        public string PtCode { get; set; } = string.Empty;
        public string PtName { get; set; } = string.Empty;
        public decimal? PtCTds { get; set; }
        public decimal? PtITds { get; set; }
        public decimal? PtCSc { get; set; }
        public decimal? PtISc { get; set; }
        public string? PtTaxDeductionAccount { get; set; }
        public decimal? PtCEc { get; set; }
        public decimal? PtIEc { get; set; }
        public string? PtSection { get; set; }
        public decimal? PtCShEducationCess { get; set; }
        public decimal? PtIShEducationCess { get; set; }
}
#endregion

#region Finance_UpdatePartyTypeDto
public class Finance_UpdatePartyTypeDto
{
        public string PtName { get; set; } = string.Empty;
        public decimal? PtCTds { get; set; }
        public decimal? PtITds { get; set; }
        public decimal? PtCSc { get; set; }
        public decimal? PtISc { get; set; }
        public string? PtTaxDeductionAccount { get; set; }
        public decimal? PtCEc { get; set; }
        public decimal? PtIEc { get; set; }
        public string? PtSection { get; set; }
        public decimal? PtCShEducationCess { get; set; }
        public decimal? PtIShEducationCess { get; set; }
}
#endregion        