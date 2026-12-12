//==============================Application@DTOs==============================
//== AUTHOR NAME : YOGRAJ VERMA
//== CREATE DATE : 29 Jun 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.HRMS.Master;

#region HRMS_BankExportRow
public class HRMS_BankExportRow
{
    //======= Row Number 1 ===========
    [Display(Name = "Bank Code")]
    [ExportColumn(1)]
    public string? BankCode { get; set; }

    //======= Row Number 2 ===========
    [Display(Name = "Bank Name")]
    [ExportColumn(2)]
    public string? BankName { get; set; }

    //======= Row Number 3 ===========
    [Display(Name = "Address Line 1")]
    [ExportColumn(3)]
    public string? AddressLine1 { get; set; }

    //======= Row Number 4 ===========
    [Display(Name = "Address Line 2")]
    [ExportColumn(4)]
    public string? AddressLine2 { get; set; }

    //======= Row Number 5 ===========
    [Display(Name = "Account Number")]
    [ExportColumn(5)]
    public string? AccountNumber { get; set; }

    //======= Row Number 6 ===========
    [Display(Name = "Branch Code")]
    [ExportColumn(6)]
    public string? BranchCode { get; set; }

    //======= Row Number 7 ===========
    [Display(Name = "Reference Code")]
    [ExportColumn(7)]
    public string? ReferenceCode { get; set; }

    //======= Row Number 8 ===========
    [Display(Name = "Description")]
    [ExportColumn(8)]
    public string? Description { get; set; }

    //======= Row Number 9 ===========
    [Display(Name = "Pay Identifier")]
    [ExportColumn(9)]
    public string? PayIdentifier { get; set; }

    //======= Row Number 10 ===========
    [Display(Name = "Debit Account Number")]
    [ExportColumn(10)]
    public string? DebitAccountNumber { get; set; }
}
#endregion

#region HRMS_BankLookupDto
public class HRMS_BankLookupDto
{
    public int? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region HRMS_BankDto        
public class HRMS_BankDto
{
        public short BCode { get; set; }
        public string BName { get; set; } = string.Empty;
        public string? BAddressLine1 { get; set; }
        public string? BAddressLine2 { get; set; }
        public string? BAccountNo { get; set; }
        public string? BBranchCode { get; set; }
        public string? BRefCode { get; set; }
        public string? BDescription { get; set; }
        public string? BPayIdentifier { get; set; }
        public string? BDebitAcNo { get; set; }
}
#endregion

#region HRMS_CreateBankDto
public class HRMS_CreateBankDto
{
        public short BCode { get; set; }
        public string BName { get; set; } = string.Empty;
        public string? BAddressLine1 { get; set; }
        public string? BAddressLine2 { get; set; }
        public string? BAccountNo { get; set; }
        public string? BBranchCode { get; set; }
        public string? BRefCode { get; set; }
        public string? BDescription { get; set; }
        public string? BPayIdentifier { get; set; }
        public string? BDebitAcNo { get; set; }
}
#endregion

#region HRMS_UpdateBankDto
public class HRMS_UpdateBankDto
{
     //   public short BCode { get; set; }
        public string BName { get; set; } = string.Empty;
        public string? BAddressLine1 { get; set; }
        public string? BAddressLine2 { get; set; }
        public string? BAccountNo { get; set; }
        public string? BBranchCode { get; set; }
        public string? BRefCode { get; set; }
        public string? BDescription { get; set; }
        public string? BPayIdentifier { get; set; }
        public string? BDebitAcNo { get; set; }
}
#endregion        