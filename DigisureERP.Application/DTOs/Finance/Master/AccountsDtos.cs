//==============================Application@DTOs==============================
//== AUTHOR NAME :Jaya Srivastava
//== CREATE DATE : 09 Jul 2026
//============================================================================
using DigisureERP.Application.Common.Export;
using System.ComponentModel.DataAnnotations;

namespace DigisureERP.Application.DTOs.Finance.Master;

#region Finance_AccountsExportRow
public class Finance_AccountsExportRow
{
    [Display(Name = "A Code")]
    [ExportColumn(1)]
    public string? ACode { get; set; }
    [Display(Name = "A Name")]
    [ExportColumn(2)]
    public string? AName { get; set; }
    [Display(Name = "A Ledger")]
    [ExportColumn(3)]
    public string? ALedger { get; set; }
    [Display(Name = "A Cop Code")]
    [ExportColumn(4)]
    public string? ACopCode { get; set; }
    [Display(Name = "A Cop Rate")]
    [ExportColumn(5)]
    public string? ACopRate { get; set; }
    [Display(Name = "A Op Bal")]
    [ExportColumn(6)]
    public string? AOpBal { get; set; }
    [Display(Name = "A Db Cr")]
    [ExportColumn(7)]
    public string? ADbCr { get; set; }
    [Display(Name = "A Quantity")]
    [ExportColumn(8)]
    public string? AQuantity { get; set; }
    [Display(Name = "A Op Qty")]
    [ExportColumn(9)]
    public string? AOpQty { get; set; }
    [Display(Name = "A Type")]
    [ExportColumn(10)]
    public string? AType { get; set; }
    [Display(Name = "A Prov Code")]
    [ExportColumn(11)]
    public string? AProvCode { get; set; }
    [Display(Name = "A Db Bspl Head")]
    [ExportColumn(12)]
    public string? ADbBsplHead { get; set; }
    [Display(Name = "A Cr Bspl Head")]
    [ExportColumn(13)]
    public string? ACrBsplHead { get; set; }
    [Display(Name = "A Auto Ref")]
    [ExportColumn(14)]
    public string? AAutoRef { get; set; }
    [Display(Name = "A Alias")]
    [ExportColumn(15)]
    public string? AAlias { get; set; }
    [Display(Name = "A Lock")]
    [ExportColumn(16)]
    public string? ALock { get; set; }
    [Display(Name = "A Clubbed Ledger")]
    [ExportColumn(17)]
    public string? AClubbedLedger { get; set; }
    [Display(Name = "A Cr Date")]
    [ExportColumn(18)]
    public string? ACrDate { get; set; }
    [Display(Name = "A Old Code")]
    [ExportColumn(19)]
    public string? AOldCode { get; set; }
    [Display(Name = "A Last Clos")]
    [ExportColumn(20)]
    public string? ALastClos { get; set; }
    [Display(Name = "A Last Db Cr")]
    [ExportColumn(21)]
    public string? ALastDbCr { get; set; }
    [Display(Name = "A Last Clos Qty")]
    [ExportColumn(22)]
    public string? ALastClosQty { get; set; }
    [Display(Name = "A Last Db Bspl Head")]
    [ExportColumn(23)]
    public string? ALastDbBsplHead { get; set; }
    [Display(Name = "A Last Cr Bspl Head")]
    [ExportColumn(24)]
    public string? ALastCrBsplHead { get; set; }
    [Display(Name = "A Closing Bal")]
    [ExportColumn(25)]
    public string? AClosingBal { get; set; }
    [Display(Name = "A Trial Serial")]
    [ExportColumn(26)]
    public string? ATrialSerial { get; set; }
    [Display(Name = "S Old Code")]
    [ExportColumn(27)]
    public string? SOldCode { get; set; }
    [Display(Name = "A Cc Mandatory")]
    [ExportColumn(28)]
    public string? ACcMandatory { get; set; }
    [Display(Name = "A Ac Group")]
    [ExportColumn(29)]
    public string? AAcGroup { get; set; }
    [Display(Name = "A Dont Take Cc")]
    [ExportColumn(30)]
    public string? ADontTakeCc { get; set; }
    [Display(Name = "A U Code")]
    [ExportColumn(31)]
    public string? AUCode { get; set; }
    [Display(Name = "A Date Time")]
    [ExportColumn(32)]
    public string? ADateTime { get; set; }
    [Display(Name = "A Tag Opening")]
    [ExportColumn(33)]
    public string? ATagOpening { get; set; }
    [Display(Name = "A Sheetname")]
    [ExportColumn(34)]
    public string? ASheetname { get; set; }
    [Display(Name = "A Dr Cellname")]
    [ExportColumn(35)]
    public string? ADrCellname { get; set; }
    [Display(Name = "A Cr Cellname")]
    [ExportColumn(36)]
    public string? ACrCellname { get; set; }
    [Display(Name = "A Print Qty")]
    [ExportColumn(37)]
    public string? APrintQty { get; set; }
    [Display(Name = "A Nature")]
    [ExportColumn(38)]
    public string? ANature { get; set; }
    [Display(Name = "A Rcm Applicable")]
    [ExportColumn(39)]
    public string? ARcmApplicable { get; set; }
}
#endregion

#region Finance_AccountsLookupDto
public class Finance_AccountsLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_AccountGroupLookupDto
// Read-only lookup source for AAcGroup (Finance.Account_Group — no CRUD
// module exists for this table in this project). See AccountGroupLookup.sql
// for details.
public class Finance_AccountGroupLookupDto
{
    public string? id { get; set; }
    public string? name { get; set; } = "";
}
#endregion

#region Finance_AccountsDto        
public class Finance_AccountsDto
{
    public string ACode { get; set; } = string.Empty;
    public string? AName { get; set; }
    public string? ALedger { get; set; }
    public short? ACopCode { get; set; }
    public decimal? ACopRate { get; set; }
    public decimal? AOpBal { get; set; }
    public bool? ADbCr { get; set; }
    public bool? AQuantity { get; set; }
    public decimal? AOpQty { get; set; }
    public short? AType { get; set; }
    public string? AProvCode { get; set; }
    public decimal? ADbBsplHead { get; set; }
    public decimal? ACrBsplHead { get; set; }
    public bool? AAutoRef { get; set; }
    public string? AAlias { get; set; }
    public bool? ALock { get; set; }
    public bool? AClubbedLedger { get; set; }
    public DateTime? ACrDate { get; set; }
    public string? AOldCode { get; set; }
    public decimal? ALastClos { get; set; }
    public bool? ALastDbCr { get; set; }
    public decimal? ALastClosQty { get; set; }
    public decimal? ALastDbBsplHead { get; set; }
    public decimal? ALastCrBsplHead { get; set; }
    public decimal? AClosingBal { get; set; }
    public string? ATrialSerial { get; set; }
    public string? SOldCode { get; set; }
    public bool? ACcMandatory { get; set; }
    public string? AAcGroup { get; set; }
    public bool? ADontTakeCc { get; set; }
    public string? AUCode { get; set; }
    public DateTime? ADateTime { get; set; }
    public decimal? ATagOpening { get; set; }
    public string? ASheetname { get; set; }
    public string? ADrCellname { get; set; }
    public string? ACrCellname { get; set; }
    public bool? APrintQty { get; set; }
    public byte? ANature { get; set; }
    public bool? ARcmApplicable { get; set; }
}
#endregion

#region Finance_CreateAccountsDto
public class Finance_CreateAccountsDto
{
    public string ACode { get; set; } = string.Empty;
    public string? AName { get; set; }
    public string? ALedger { get; set; }
    public short? ACopCode { get; set; }
    public decimal? ACopRate { get; set; }
    public decimal? AOpBal { get; set; }
    public bool? ADbCr { get; set; }
    public bool? AQuantity { get; set; }
    public decimal? AOpQty { get; set; }
    public short? AType { get; set; }
    public string? AProvCode { get; set; }
    public decimal? ADbBsplHead { get; set; }
    public decimal? ACrBsplHead { get; set; }
    public bool? AAutoRef { get; set; }
    public string? AAlias { get; set; }
    public bool? ALock { get; set; }
    public bool? AClubbedLedger { get; set; }
    public DateTime? ACrDate { get; set; }
    public string? AOldCode { get; set; }
    public decimal? ALastClos { get; set; }
    public bool? ALastDbCr { get; set; }
    public decimal? ALastClosQty { get; set; }
    public decimal? ALastDbBsplHead { get; set; }
    public decimal? ALastCrBsplHead { get; set; }
    public decimal? AClosingBal { get; set; }
    public string? ATrialSerial { get; set; }
    public string? SOldCode { get; set; }
    public bool? ACcMandatory { get; set; }
    public string? AAcGroup { get; set; }
    public bool? ADontTakeCc { get; set; }
    public string? AUCode { get; set; }
    public DateTime? ADateTime { get; set; }
    public decimal? ATagOpening { get; set; }
    public string? ASheetname { get; set; }
    public string? ADrCellname { get; set; }
    public string? ACrCellname { get; set; }
    public bool? APrintQty { get; set; }
    public byte? ANature { get; set; }
    public bool? ARcmApplicable { get; set; }
}
#endregion

#region Finance_UpdateAccountsDto
public class Finance_UpdateAccountsDto
{
    // NOTE: AName intentionally NOT included — the stored procedure enforces
    // "ACCOUNTS NAME UPDATION NOT ALLOWED CALL ADMINISTRATOR" as a hard
    // business rule. Same immutable-after-creation treatment already given
    // to ACode (also excluded from this DTO).
    public string? ALedger { get; set; }
    public short? ACopCode { get; set; }
    public decimal? ACopRate { get; set; }
    public decimal? AOpBal { get; set; }
    public bool? ADbCr { get; set; }
    public bool? AQuantity { get; set; }
    public decimal? AOpQty { get; set; }
    public short? AType { get; set; }
    public string? AProvCode { get; set; }
    public decimal? ADbBsplHead { get; set; }
    public decimal? ACrBsplHead { get; set; }
    public bool? AAutoRef { get; set; }
    public string? AAlias { get; set; }
    public bool? ALock { get; set; }
    public bool? AClubbedLedger { get; set; }
    public DateTime? ACrDate { get; set; }
    public string? AOldCode { get; set; }
    public decimal? ALastClos { get; set; }
    public bool? ALastDbCr { get; set; }
    public decimal? ALastClosQty { get; set; }
    public decimal? ALastDbBsplHead { get; set; }
    public decimal? ALastCrBsplHead { get; set; }
    public decimal? AClosingBal { get; set; }
    public string? ATrialSerial { get; set; }
    public string? SOldCode { get; set; }
    public bool? ACcMandatory { get; set; }
    public string? AAcGroup { get; set; }
    public bool? ADontTakeCc { get; set; }
    public string? AUCode { get; set; }
    public DateTime? ADateTime { get; set; }
    public decimal? ATagOpening { get; set; }
    public string? ASheetname { get; set; }
    public string? ADrCellname { get; set; }
    public string? ACrCellname { get; set; }
    public bool? APrintQty { get; set; }
    public byte? ANature { get; set; }
    public bool? ARcmApplicable { get; set; }
}
#endregion
#region Finance_InvalidLedgerAccountDto
public class Finance_InvalidLedgerAccountDto
{
    public string ACode { get; set; } = string.Empty;
    public string? AName { get; set; }
    public string? ALedger { get; set; }
}
#endregion

#region Finance_FixInvalidLedgerResultDto
public class Finance_FixInvalidLedgerResultDto
{
    public int AffectedRows { get; set; }
    public bool Success { get; set; }
    public string? Message { get; set; }
}
#endregion
