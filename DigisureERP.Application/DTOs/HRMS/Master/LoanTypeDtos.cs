//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_LoanTypeExportRow
public class HRMS_LoanTypeExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Loan Type Code")]
    [ExportColumn(1)]
    public string? LoanTypeCode { get; set; }


    //======= Row Number 2 ===========
    [Display(Name = "Loan Type Name")]
    [ExportColumn(2)]
    public string? LoanTypeName { get; set; }


    //======= Row Number 3 ===========
    [Display(Name = "Interest Percent")]
    [ExportColumn(3)]
    public decimal? InterestPercent { get; set; }


    //======= Row Number 4 ===========
    [Display(Name = "Loan Type")]
    [ExportColumn(4)]
    public byte LoanType { get; set; }


    //======= Row Number 5 ===========
    [Display(Name = "Account Code")]
    [ExportColumn(5)]
    public string? AccountCode { get; set; }


    //======= Row Number 6 ===========
    [Display(Name = "SL HEAD")]
    [ExportColumn(6)]
    public string? SLHEAD { get; set; }


    //======= Row Number 7 ===========
    [Display(Name = "Deduction Type")]
    [ExportColumn(7)]
    public short? DeductionType { get; set; }


    //======= Row Number 8 ===========
    [Display(Name = "Sequence")]
    [ExportColumn(8)]
    public short? Sequence { get; set; }
}
#endregion

#region HRMS_LoanTypeLookupDto
public class HRMS_LoanTypeLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_LoanTypeDto        
public class HRMS_LoanTypeDto
{
        public string LtCode { get; set; } = string.Empty;
        public string LtName { get; set; } = string.Empty;
        public decimal LtIntPercent { get; set; }
        public byte LtType { get; set; }
        public string? LtAcCode { get; set; }
        public string? LtSlHead { get; set; }
        public short? LtDedType { get; set; }
        public short? LtSequence { get; set; }
}
#endregion

#region HRMS_CreateLoanTypeDto
public class HRMS_CreateLoanTypeDto
{
        public string LtCode { get; set; } = string.Empty;
        public string LtName { get; set; } = string.Empty;
        public decimal LtIntPercent { get; set; }
        public byte LtType { get; set; }
        public string? LtAcCode { get; set; }
        public string? LtSlHead { get; set; }
        public short? LtDedType { get; set; }
        public short? LtSequence { get; set; }
}
#endregion

#region HRMS_UpdateLoanTypeDto
public class HRMS_UpdateLoanTypeDto
{
    public string LtCode { get; set; } = string.Empty;
    public string LtName { get; set; } = string.Empty;
    public decimal LtIntPercent { get; set; }
    public byte LtType { get; set; }
    public string? LtAcCode { get; set; }
    public string? LtSlHead { get; set; }
    public short? LtDedType { get; set; }
    public short? LtSequence { get; set; }
}
#endregion        