//==============================Domain@Entities===============================
//== AUTHOR NAME :Jaya Srivastava
//== CREATE DATE : 09 Jul 2026
//============================================================================
namespace DigisureERP.Domain.Entities.Finance.Master;
public class Accounts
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